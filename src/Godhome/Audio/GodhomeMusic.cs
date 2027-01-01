// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using TransitionToAudioSnapshot = HutongGames.PlayMaker.Actions.TransitionToAudioSnapshot;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;

namespace Godhome;

/// <summary>
/// [Godhome] 神居战斗音乐：像前作神居里奥罗与马托、画师希欧、大师斯莱那样，几个“从 NPC 变成对手、本来没有自己战斗曲”的 Boss
/// 在神居里改放神居的战斗曲（插件目录 music/godhome.mp3）。哪些 Boss、换掉哪首原曲写在 bosses.json 的 music.replace
/// （原版 MusicCue 的名字）。只在神居的战斗里（ModeController 的 ToFight / Fight / Won）、这一场的场景里换。
/// 设置 Audio.BossMusic（游戏“声音”设置里的一行）：
/// - 神居（Godhome，默认）：只换 music.replace 里的；
/// - 全部（AllBosses）：另外，没有专属战斗曲（music.own）的 Boss 整场都放神居战斗曲，做法照前作神居（GodhomeMusic.Arena.cs）：
///   音乐归场地管，进场就起播，打赢、转场都不断，下一场接着放。有专属曲的 Boss 和“神居”一样走下面这套；
/// - 原版（Original）：都不换。
/// 万神殿里用“神居”时，以及“全部”下两场专属曲相同的，下一场开战曲相同就越过退场和进场的临时停乐，保持播放位置。
/// 战斗中（暂停菜单里）改设置，正在放的曲子马上换过去。
///
/// 做法：AudioManager.ApplyMusicCue 的前缀把要放的 MusicCue 换成我们做的一份（主声道放这首曲子）。
/// 游戏判断“是不是同一首”是比 MusicCue 本身，所以所有要换的原曲都换成同一份替身：重复放、或者从场景的背景乐换到 Boss 的战斗曲，
/// 都接着放，不会从头开始（0.14.0 以前每首原曲一份替身，“全部”下进场的背景乐换到开打的战斗曲会重头放）。
///
/// 另外修一个模组自己带来的问题（蕾丝第一战没有音乐）：神居把人直接放在开战范围里，有的 Boss 进场零点几秒就开打、放了战斗曲
/// 或换了混音快照；场景管理器自己的背景乐和混音快照（CustomSceneManager 等镜头对准主角以后才放）晚一步到，把 Boss 的顶掉了。
/// 原版里玩家要从场景口走过去，场景的早就放了，Boss 的在后面。所以这一场里，场景管理器进场时的这两样晚于 Boss 的到了，就挡掉
/// （记日志），最后的结果和原版的先后一样：
/// - 背景乐：Boss 已经放了曲子（这一场、这个场景，现在放的还是它）就挡；
/// - 混音快照：Boss 已经换过音乐快照（这一场、这个场景）就挡；Boss 没换过就照放（原版里也是场景的快照留到最后）。
/// 只认场景管理器进场时那一次调用（看调用栈）。万神殿续播另行处理进场时的临时换曲和静音。
/// </summary>
internal static partial class GodhomeMusic
{
    internal const string FileName = "godhome.mp3";

    private enum LoadState
    {
        NotStarted,
        Loading,
        Ready,
        Failed,
    }

    private static LoadState state = LoadState.NotStarted;
    private static AudioClip? clip;
    private static string loadNote = "";

    /// <summary>替身（所有要换的原曲共用这一份）。</summary>
    private static MusicCue? swap;

    private static bool IsSwap(MusicCue? cue) => cue != null && swap != null && ReferenceEquals(cue, swap);

    // 这一场（FightSerial）里 Boss 一方（不是场景管理器进场时）最近一次放的曲子（AudioManager 实际记下的那首：解析过替代曲、换过替身）
    // 和换的音乐快照，以及当时的场景。换一场就清空。
    private static int trackedSerial = -1;
    private static MusicCue? fightCue;
    private static string fightCueScene = "";
    private static AudioMixerSnapshot? fightSnapshot;
    private static string fightSnapshotScene = "";

    // 这一场的场景（ModeController.ScenesOf），按场次缓存。
    private static int scenesSerial = -1;
    private static HashSet<string> fightScenes = new(StringComparer.Ordinal);

    /// <summary>曲子还没读好时有一场要换：读好后把正在放的换过去。</summary>
    private static bool pendingReapply;

    private static readonly AccessTools.FieldRef<MusicCue, MusicCue.MusicChannelInfo[]> ChannelInfos =
        AccessTools.FieldRefAccess<MusicCue, MusicCue.MusicChannelInfo[]>("channelInfos");

    private static readonly AccessTools.FieldRef<MusicCue, AudioMixerSnapshot> CueSnapshot =
        AccessTools.FieldRefAccess<MusicCue, AudioMixerSnapshot>("snapshot");

    private static readonly AccessTools.FieldRef<MusicCue, string> CueEventName =
        AccessTools.FieldRefAccess<MusicCue, string>("originalMusicEventName");

    private static readonly AccessTools.FieldRef<MusicCue.MusicChannelInfo, AudioClip> InfoClip =
        AccessTools.FieldRefAccess<MusicCue.MusicChannelInfo, AudioClip>("clip");

    internal static string FilePath => Path.Combine(GodhomePlugin.PluginDir, "music", FileName);

    internal static bool Ready => state == LoadState.Ready && clip != null;

    private static BossMusicMode Mode => GodhomeConfig.BossMusic.Value;

    /// <summary>插件启动时调：设置不是原版就先把曲子读进来；改成不是原版时再读（原版不占内存）。战斗中改设置，正在放的马上换。</summary>
    internal static void Install(MonoBehaviour host)
    {
        GodhomeConfig.BossMusic.SettingChanged += (_, _) =>
        {
            continuing = null;
            if (Mode != BossMusicMode.Original)
            {
                EnsureLoaded(host);
            }
            Reapply();
        };
        if (Mode != BossMusicMode.Original)
        {
            EnsureLoaded(host);
        }
    }

    internal static void EnsureLoaded(MonoBehaviour host)
    {
        if (state != LoadState.NotStarted || host == null)
        {
            return;
        }
        state = LoadState.Loading;
        host.StartCoroutine(LoadRoutine());
    }

    private static IEnumerator LoadRoutine()
    {
        string path = FilePath;
        if (!File.Exists(path))
        {
            Fail($"找不到曲子文件 / music file not found: {path}");
            yield break;
        }
        UnityWebRequest req;
        try
        {
            req = UnityWebRequestMultimedia.GetAudioClip(new Uri(path).AbsoluteUri, AudioType.MPEG);
            if (req.downloadHandler is DownloadHandlerAudioClip dh)
            {
                // 整首读进内存、保持压缩（播放时再解码）：不常驻几十兆的 PCM，也不在战斗中从磁盘流式读。
                dh.streamAudio = false;
                dh.compressed = true;
            }
        }
        catch (Exception e)
        {
            Fail($"读不了曲子 / cannot load the music: {e.Message}");
            yield break;
        }
        using (req)
        {
            yield return req.SendWebRequest();
            AudioClip? c = null;
            string error = "";
            try
            {
                if (req.result == UnityWebRequest.Result.Success)
                {
                    c = DownloadHandlerAudioClip.GetContent(req);
                }
                else
                {
                    error = req.error ?? req.result.ToString();
                }
            }
            catch (Exception e)
            {
                error = e.Message;
            }
            if (c == null || c.length <= 0f)
            {
                Fail($"曲子解不开 / the music could not be decoded: {(error.Length > 0 ? error : "empty clip")} ({path})");
                yield break;
            }
            c.name = "Godhome Battle";
            c.hideFlags = HideFlags.DontUnloadUnusedAsset;
            clip = c;
            state = LoadState.Ready;
            loadNote = $"{c.length:0.0}s {c.frequency}Hz x{c.channels}";
            GodhomePlugin.Log.LogInfo($"[Godhome] 神居战斗音乐已读入 / Godhome battle music loaded: {loadNote}");
        }
        if (pendingReapply)
        {
            pendingReapply = false;
            Reapply();
        }
    }

    private static void Fail(string why)
    {
        state = LoadState.Failed;
        loadNote = why;
        GodhomePlugin.Log.LogWarning($"[Godhome] {why}；这些 Boss 照常放原版音乐 / those bosses keep their original music");
    }

    /// <summary>神居的战斗（进场中、开打以后、刚赢）里。won = 已经赢了（Boss 自己在结尾换回场景音乐是正常的，不挡）。</summary>
    private static bool InFight(out BossDef boss, out bool won)
    {
        ModeController? mc = ModeController.Instance;
        boss = null!;
        won = false;
        if (mc == null || mc.CurrentBoss == null || mc.State is not (LoomState.ToFight or LoomState.Fight or LoomState.Won))
        {
            return false;
        }
        boss = mc.CurrentBoss;
        won = mc.State == LoomState.Won;
        int serial = mc.FightSerial;
        if (serial != scenesSerial)
        {
            fightScenes = new HashSet<string>(ModeController.ScenesOf(boss), StringComparer.Ordinal);
            scenesSerial = serial;
        }
        if (serial != trackedSerial)
        {
            // 换了一场（包括同一个场景里重打）：上一场记下的都不算（Codex 审查）。
            trackedSerial = serial;
            fightCue = null;
            fightCueScene = "";
            fightSnapshot = null;
            fightSnapshotScene = "";
            ForgetWanted();
        }
        return true;
    }

    /// <summary>当前场景是不是这一场的场景（进场时旧场景还没卸掉，那边晚到的音乐不算这一场的，Codex 审查）。</summary>
    private static bool InFightScene(string scene) => scene.Length > 0 && fightScenes.Contains(scene);

    private static bool HasSound(MusicCue? cue)
    {
        if (cue == null)
        {
            return false;
        }
        MusicCue.MusicChannelInfo[]? infos = ChannelInfos(cue);
        return infos != null && infos.Any(i => i != null && i.IsEnabled);
    }

    private static string SceneName()
    {
        GameManager? gm = GameManager.SilentInstance;
        return gm != null ? gm.sceneName ?? "" : "";
    }

    /// <summary>只在调用栈里看到来源（含回调和协程）才认。区分场景背景乐、波次战和 Boss 自己的动作。</summary>
    private static bool CalledBy(Type owner)
    {
        try
        {
            System.Diagnostics.StackFrame[]? frames = new System.Diagnostics.StackTrace(2, false).GetFrames();
            if (frames == null)
            {
                return false;
            }
            for (int i = 0; i < frames.Length && i < 10; i++)
            {
                Type? t = frames[i].GetMethod()?.DeclaringType;
                if (t != null && (t == owner || t.DeclaringType == owner))
                {
                    return true;
                }
            }
        }
        catch (Exception)
        {
            // 取不到调用栈：当不是。
        }
        return false;
    }

    // 原版按 MusicCue 对象判断是否重播。保留正在放的对象，直到下一场真正发出战斗曲。
    // 不跨休息点。机枢舞者一类自行演奏、没有开场 MusicCue 的战斗也不接。
    private static MusicCue? continuing;
    private static int continueToSerial;
    private const float IntroTimeout = 12f;
    private static AudioMixerSnapshot? actionOnly;
    private static int actionSerial;

    private static readonly AccessTools.FieldRef<AudioManager, AudioMixer> MusicMixer =
        AccessTools.FieldRefAccess<AudioManager, AudioMixer>("musicMixer");

    private static bool SameTrack(BossDef next, MusicCue current)
    {
        if (Mode == BossMusicMode.Original || next.MusicStart.Length == 0 || !HasSound(current))
        {
            return false;
        }
        bool replace = Ready && WantsSwap(next, next.MusicStart, won: false, audible: true);
        return replace ? IsSwap(current) : !IsSwap(current) && current.name == next.MusicStart;
    }

    // 部分 Boss 先在 Die 状态关音乐，稍后才到判胜动作。只跳过这一次音乐淡出，
    // 保留换阶段、脱战以及其他混音器的静音。
    internal static bool SkipDeathFade(TransitionToAudioSnapshot action)
    {
        try
        {
            ModeController? mc = ModeController.Instance;
            if (mc == null || mc.State != LoomState.Fight || mc.Run is not { IsLast: false, RestNext: false } run
                || Mode == BossMusicMode.Original || action.State?.Name != "Die" || action.Owner == null
                || !run.Current.BossObjects.Contains(action.Owner.name, StringComparer.Ordinal)
                || action.snapshot?.Value is not AudioMixerSnapshot snapshot || snapshot.name != "Silent")
            {
                return false;
            }
            AudioManager? am = GameManager.SilentInstance?.AudioManager;
            return am != null && snapshot.audioMixer == MusicMixer(am) && am.CurrentMusicCue != null
                && SameTrack(run.Def.Bosses[run.Index + 1], am.CurrentMusicCue);
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 退场淡出检查失败 / music fade check failed: {e.Message}");
            return false;
        }
    }

    internal static void OnVictory(ModeController mc)
    {
        continuing = null;
        try
        {
            PantheonRun? run = mc.Run;
            if (run == null || run.IsLast || run.RestNext || Mode == BossMusicMode.Original || ArenaPlays(run.Current))
            {
                return;
            }
            AudioManager? am = GameManager.SilentInstance?.AudioManager;
            MusicCue? current = am != null ? am.CurrentMusicCue : null;
            BossDef next = run.Def.Bosses[run.Index + 1];
            if (am == null || current == null || !SameTrack(next, current))
            {
                return;
            }
            continuing = current;
            continueToSerial = mc.FightSerial + 1;
            // HealthManager.Die 可能先开始淡出，随后才发 OnDeath。取消已有淡出和延迟静音，
            // 不动 AudioSource、播放时间、音乐音量滑块或转场铃声。
            AudioMixerSnapshot normal = MusicMixer(am).FindSnapshot("Normal");
            if (normal != null)
            {
                am.ApplyMusicSnapshot(normal, 0f, 0f);
            }
            GodhomePlugin.Log.LogInfo($"[Godhome] 万神殿音乐续播 / keeping music: {run.Current.Id} → {next.Id} ({current.name})");
        }
        catch (Exception e)
        {
            continuing = null;
            GodhomePlugin.Log.LogWarning($"[Godhome] 续播检查失败 / music carry failed: {e.Message}");
        }
    }

    private static bool Continuing(AudioManager am)
    {
        ModeController? mc = ModeController.Instance;
        if (continuing == null || mc == null || mc.Run == null || am.CurrentMusicCue != continuing)
        {
            return false;
        }
        // 按场次限定。下一场的开场动作缺失或改名时，也不能一直挡住它自己的音乐。
        return mc.State == LoomState.Won && mc.FightSerial + 1 == continueToSerial
            || mc.FightSerial == continueToSerial && (mc.State == LoomState.ToFight
                || mc.State == LoomState.Fight && mc.FightElapsed < IntroTimeout);
    }

    // Boss 的 FSM、死亡特效会直接切快照，绕过 AudioManager。只处理游戏音乐混音器。
    internal static bool BeforeTransition(AudioMixerSnapshot snapshot, float time)
    {
        try
        {
            ModeController? mc = ModeController.Instance;
            if (ours || mc == null || !mc.InMode || snapshot == null)
            {
                return true;
            }
            AudioManager? am = GameManager.SilentInstance?.AudioManager;
            if (am == null || snapshot.audioMixer != MusicMixer(am))
            {
                return true;
            }
            if (ArenaOwns(am))
            {
                return !HoldTransition(snapshot);
            }
            // 单场也要看：换成 Action Only 声道的 Boss，单场里神居曲一样会没声音（续播只在万神殿里，Continuing 自己会看 Run）。
            if (mc.State is not (LoomState.ToFight or LoomState.Fight or LoomState.Won))
            {
                return true;
            }
            NoteTransition(snapshot);
            if ((snapshot.name is "Silent" or "Sub Area") && Continuing(am))
            {
                return false;
            }
            // 天涯守望者、恐怖之爪等原曲有单独的 Action 声道，神居曲只有主声道。
            if (snapshot.name == "Action Only")
            {
                AudioMixerSnapshot? normal = IsSwap(am.CurrentMusicCue) ? snapshot.audioMixer.FindSnapshot("Normal") : null;
                if (normal != null)
                {
                    normal.TransitionTo(time);
                }
                // 记下 Boss 原本要用的声道，暂停菜单来回切方案时一起恢复。
                actionOnly = snapshot;
                actionSerial = mc.FightSerial;
                return normal == null;
            }
            actionOnly = null;
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 音乐快照续播失败 / music snapshot carry failed: {e.Message}");
        }
        return true;
    }

    private static bool reapplying;

    /// <summary>
    /// 离场或模式重置时：替身没在放就销毁，也不再记着换掉的原曲（避免跨场钉住原场景的 MusicCue/AudioClip，
    /// 或在卸载后泄漏 DontUnloadUnusedAsset 实例）。正在放的留着，下一个房间换曲以后再说。
    /// </summary>
    internal static void ReleaseSwaps()
    {
        continuing = null;
        actionOnly = null;
        ForgetWanted();
        if (swap == null)
        {
            swap = null;
            return;
        }
        if (IsSwap(GameManager.UnsafeInstance?.AudioManager?.CurrentMusicCue))
        {
            return;
        }
        UnityEngine.Object.Destroy(swap);
        swap = null;
    }

    /// <summary>原曲的替身：主声道放神居战斗曲，快照跟着最近换掉的原曲（AudioManager.ApplyMusicCue 不换快照，换快照的是 FSM 自己）。</summary>
    private static MusicCue SwapFor(MusicCue original)
    {
        MusicCue s = EnsureSwap();
        CueSnapshot(s) = original.Snapshot;
        return s;
    }

    private static MusicCue EnsureSwap()
    {
        if (swap == null)
        {
            swap = ScriptableObject.CreateInstance<MusicCue>();
            swap.name = "Godhome Battle";
            swap.hideFlags = HideFlags.DontUnloadUnusedAsset;
            var main = new MusicCue.MusicChannelInfo();
            InfoClip(main) = clip!;
            ChannelInfos(swap) = new[] { main };
            CueEventName(swap) = "Godhome";
        }
        return swap;
    }

    /// <summary>
    /// 这一场要不要换这首原曲。神居：表里写了它。全部：另外，没有专属曲的 Boss 还没赢的时候，有声音的曲子都换
    /// （没声音的是 Boss 故意停乐，照放）。原版：不换。
    /// </summary>
    private static bool WantsSwap(BossDef boss, MusicCue resolved, bool won) =>
        !IsSwap(resolved) && WantsSwap(boss, resolved.name, won, HasSound(resolved));

    private static bool WantsSwap(BossDef boss, string name, bool won, bool audible) =>
        Mode != BossMusicMode.Original && (boss.MusicReplace.Contains(name, StringComparer.Ordinal)
            || Mode == BossMusicMode.AllBosses && !boss.MusicOwn && !won && audible);

    /// <summary>AudioManager.ApplyMusicCue 的前缀（见 GodhomeMusicPatch）。返回 false = 不放。</summary>
    internal static bool BeforeApplyMusicCue(AudioManager am, ref MusicCue musicCue)
    {
        try
        {
            if (ours || musicCue == null || AudioManager.BlockAudioChange)
            {
                return true;
            }
            if (ArenaOwns(am))
            {
                HoldCue(musicCue);
                return false;
            }
            if (!InFight(out BossDef boss, out bool won))
            {
                return true;
            }
            MusicCue raw = musicCue;
            MusicCue? resolved = raw.ResolveAlternatives();
            string scene = SceneName();
            string what = raw.name + (resolved != raw ? $" → {(resolved != null ? resolved.name : "null")}" : "");
            bool carry = Continuing(am);
            if (carry && (won || !InFightScene(scene) || ModeController.Instance?.InVictoryTransition == true))
            {
                // 退场时的停乐和旧场景迟到的换曲都不能打断当前曲。
                return false;
            }
            if (!InFightScene(scene))
            {
                GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {what}（{scene} 不是这一场的场景，不管 / not this fight's scene, left alone）");
                return true;
            }
            bool fromScene = CalledBy(typeof(CustomSceneManager));
            if (!won && !reapplying)
            {
                NoteCue(resolved, fromScene);
            }

            if (carry && (fromScene || resolved == null || resolved.name != boss.MusicStart
                || boss.MusicAfterWaves && CalledBy(typeof(BattleScene))))
            {
                // 新场景先放背景乐，Boss 吼叫前还可能发 None。等实际战斗曲到来再交还原版。
                // 期间从暂停菜单切回原版时，恢复的是上面记下的新场景的音乐（NoteCue）。
                return false;
            }
            if (carry)
            {
                // 同一 MusicCue 仍交给原版，更新场景引用，不重启播放器。原曲同名但对象不同也复用旧对象。
                if (!IsSwap(continuing))
                {
                    musicCue = resolved = continuing!;
                }
                continuing = null;
                // Boss 经常直接切快照，AudioManager 看不到。记住续播时的快照，避免迟到的场景静音。
                fightSnapshot = MusicMixer(am).FindSnapshot("Normal");
                fightSnapshotScene = scene;
            }

            // 场景背景乐晚到：这一场、这个场景里 Boss 已经放了曲子（现在放的还是它），就不让它顶掉。
            if (!won && fromScene && fightCue != null && fightCueScene == scene && am.CurrentMusicCue == fightCue)
            {
                GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 场景背景乐 {what} 晚于 Boss 的 {fightCue.name}，挡掉 / the scene's music came after the boss's {fightCue.name}; blocked");
                return false;
            }
            if (resolved == null)
            {
                // AudioManager 自己也会直接返回。
                GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {what}{(fromScene ? "（场景 / scene）" : "")}");
                return true;
            }
            MusicCue applied = resolved;
            if (WantsSwap(boss, resolved, won))
            {
                if (Ready)
                {
                    bool playing = IsSwap(am.CurrentMusicCue);
                    applied = SwapFor(resolved);
                    musicCue = applied;
                    GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {what} 换成神居战斗曲 / swapped for the Godhome battle music ({boss.Id}，{Mode}{(playing ? "，接着放 / keeps playing" : "")}){(fromScene ? "（场景 / scene）" : "")}");
                }
                else
                {
                    pendingReapply = true;
                    if (state == LoadState.NotStarted && GodhomePlugin.Instance != null)
                    {
                        EnsureLoaded(GodhomePlugin.Instance);
                    }
                    GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {what} 先放原版，神居战斗曲读好后换 / original for now, swapped once the Godhome music is loaded ({state} {loadNote})");
                }
            }
            else
            {
                GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {what}{(fromScene ? "（场景 / scene）" : "")}");
            }
            if (!fromScene && !reapplying)
            {
                // 记 AudioManager 实际会记下的那首（解析过替代曲、换过替身；Codex 审查），有没有声音都算 Boss 接管了音乐。
                fightCue = applied;
                fightCueScene = scene;
            }
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 音乐替换出错，照原样放 / music swap failed, playing as is: {e.Message}");
        }
        return true;
    }

    /// <summary>AudioManager.ApplyMusicSnapshot 的前缀（见 GodhomeMusicSnapshotPatch）。返回 false = 不换。</summary>
    internal static bool BeforeApplyMusicSnapshot(AudioManager am, AudioMixerSnapshot snapshot, float delayTime)
    {
        try
        {
            if (ours || reapplying || snapshot == null)
            {
                return true;
            }
            if (ArenaOwns(am))
            {
                NoteSnapshot(snapshot, CalledBy(typeof(CustomSceneManager)));
                return false;
            }
            if (!InFight(out _, out bool won))
            {
                return true;
            }
            if (Continuing(am) && ((snapshot.name is "Silent" or "Sub Area") || CalledBy(typeof(CustomSceneManager))))
            {
                return false;
            }
            string scene = SceneName();
            if (!InFightScene(scene))
            {
                return true;
            }
            bool fromScene = CalledBy(typeof(CustomSceneManager));
            if (!won && fromScene && fightSnapshot != null && fightSnapshotScene == scene)
            {
                // 场景的混音快照晚到：Boss 已经换过（原版里场景的在前面，Boss 的留到最后）。
                GodhomePlugin.Log.LogInfo($"[Godhome] 音乐快照 / music snapshot: 场景的 {snapshot.name} 晚于 Boss 的 {fightSnapshot.name}，挡掉 / the scene's snapshot came after the boss's; blocked");
                return false;
            }
            NoteSnapshot(snapshot, fromScene);
            GodhomePlugin.Log.LogInfo($"[Godhome] 音乐快照 / music snapshot: {snapshot.name} 延迟 / delay {delayTime:0.##}s{(fromScene ? "（场景 / scene）" : "")}");
            if (!fromScene)
            {
                fightSnapshot = snapshot;
                fightSnapshotScene = scene;
            }
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 音乐快照检查出错，照原样换 / music snapshot check failed, applied as is: {e.Message}");
        }
        return true;
    }

    /// <summary>
    /// 战斗中改了设置（暂停菜单里），或者曲子刚读好：正在放的马上换（换成替身，或换回原曲；从头放）。
    /// 不在神居战斗里、已经赢了、正在放的不是表里的曲子就什么都不做。
    /// </summary>
    private static void Reapply()
    {
        try
        {
            GameManager? gm = GameManager.SilentInstance;
            AudioManager? am = gm != null ? gm.AudioManager : null;
            if (am == null || !InFight(out BossDef boss, out bool won) || won || !InFightScene(SceneName()))
            {
                return;
            }
            if (ArenaPlays(boss))
            {
                // “全部”：由场地起播（ArenaTick）。
                return;
            }
            if (arenaSerial == ModeController.Instance!.FightSerial)
            {
                ArenaHandBack(am);
                return;
            }
            MusicCue? cur = am.CurrentMusicCue;
            if (cur == null)
            {
                return;
            }
            if (IsSwap(cur))
            {
                // 正在放替身：新的设置下这首原曲不该换了（改成原版，或从全部改成神居而这首不在表里），放回原曲。
                MusicCue? from = wantedCue;
                if (from != null && !WantsSwap(boss, from, won))
                {
                    GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 设置改成 {Mode}，换回 {from.name} / setting switched to {Mode}, back to {from.name}");
                    Play(am, from);
                }
                return;
            }
            if (WantsSwap(boss, cur, won))
            {
                if (Ready)
                {
                    GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 设置改成 {Mode}，{cur.name} 马上换 / setting switched to {Mode}, swapping {cur.name} now");
                    Play(am, cur);
                }
                else
                {
                    pendingReapply = true;
                }
            }
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 改设置后换曲出错 / switching the music after the setting change failed: {e.Message}");
        }
    }

    /// <summary>改设置后马上换曲（从头放；不记成 Boss 放的曲子）。</summary>
    private static void Play(AudioManager am, MusicCue cue)
    {
        reapplying = true;
        try
        {
            am.ApplyMusicCue(cue, 0f, 0f, applySnapshot: false);
            if (actionOnly != null && ModeController.Instance?.FightSerial == actionSerial)
            {
                actionOnly.TransitionTo(0f);
            }
        }
        finally
        {
            reapplying = false;
        }
    }
}

[HarmonyPatch(typeof(AudioManager), nameof(AudioManager.ApplyMusicCue))]
internal static class GodhomeMusicPatch
{
    private static bool Prefix(AudioManager __instance, ref MusicCue musicCue) => GodhomeMusic.BeforeApplyMusicCue(__instance, ref musicCue);
}

[HarmonyPatch(typeof(AudioManager), nameof(AudioManager.ApplyMusicSnapshot), new[] { typeof(AudioMixerSnapshot), typeof(float), typeof(float), typeof(bool) })]
internal static class GodhomeMusicSnapshotPatch
{
    private static bool Prefix(AudioManager __instance, AudioMixerSnapshot snapshot, float delayTime) =>
        GodhomeMusic.BeforeApplyMusicSnapshot(__instance, snapshot, delayTime);
}

[HarmonyPatch(typeof(TransitionToAudioSnapshot), nameof(TransitionToAudioSnapshot.OnEnter))]
internal static class GodhomeMusicDeathFadePatch
{
    private static bool Prefix(TransitionToAudioSnapshot __instance)
    {
        if (!GodhomeMusic.SkipDeathFade(__instance))
        {
            return true;
        }
        __instance.Finish();
        return false;
    }
}

[HarmonyPatch(typeof(AudioMixerSnapshot), nameof(AudioMixerSnapshot.TransitionTo))]
internal static class GodhomeMusicTransitionPatch
{
    private static bool Prefix(AudioMixerSnapshot __instance, float timeToReach) => GodhomeMusic.BeforeTransition(__instance, timeToReach);
}
