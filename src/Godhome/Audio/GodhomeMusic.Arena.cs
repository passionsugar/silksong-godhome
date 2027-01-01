// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Audio;

namespace Godhome;

/// <summary>
/// [Godhome] “神居战斗音乐”选“全部”时的放法，照前作神居。
///
/// 前作怎么做的（解了前作 50 个神居战场里的 gg_music_control，挂在场景管理器上）：音乐归场地管，不归 Boss。
/// - Boss 自己 FSM 里吼完换曲、切混音快照的那几步，在神居里走不到（GGCheckIfBossScene 先跳走了），打死也没有淡出；
/// - 雕像战：进场不到一秒就放这一场的曲子，不等 Boss 吼；
/// - 万神殿：这一场和上一场是同一首（SkipIfNotStatue）就什么都不做，打赢、转场、进下一场一直接着放；
///   要换曲的场地先用 0.5 秒淡到静音，换上，再用 0.1 秒回来。
///
/// 我们只有一首神居战斗曲，所以没有专属曲（music.own）的 Boss 连着打，曲子就一直不断。这些 Boss 的场地、Boss、波次战要换的曲子和
/// 音乐混音快照，从进场到离开都不放行，只记下最后要的那一份：打到一半把设置改掉时照它恢复。
/// 有专属曲的 Boss 照原版放，和前作里的大黄蜂、螳螂领主一样，打完回到神居战斗曲从头放。休息点、大厅放自己的音乐。
/// </summary>
internal static partial class GodhomeMusic
{
    private const float ArenaFadeOut = 0.5f;
    private const float ArenaFadeIn = 0.1f;

    /// <summary>回到大厅、到了休息点，神居战斗曲还在放，说明房间没有自己的音乐（有的话人到之前就换了）：等这么久就淡掉。</summary>
    private const float LeftoverWait = 0.3f;
    private const float LeftoverFade = 1f;

    /// <summary>我们自己在换：下面这些前缀都放行。</summary>
    private static bool ours;

    /// <summary>场地已经管起来的那一场；正在淡出等换曲的起点。</summary>
    private static int arenaSerial = -1;
    private static float arenaDownAt = -1f;

    /// <summary>这一场不再管了（正在退回标题）。</summary>
    private static int arenaLetGo = -1;

    /// <summary>正在放的神居战斗曲是场地放的（不是“神居”那一档换上去的）：回到房间没有音乐接手时由我们收尾。</summary>
    private static bool arenaPlaying;
    private static float leftoverAt = -1f;
    private static bool leftoverFading;

    // 这一场里场景、Boss 最后要的曲子和音乐快照（不管放没放）。场景管理器的晚到了不顶掉 Boss 的，和原版的先后一样。
    private static MusicCue? wantedCue;
    private static bool wantedCueByBoss;
    private static AudioMixerSnapshot? wantedSnapshot;
    private static bool wantedSnapshotByBoss;

    /// <summary>这一场里静了音的、Boss 自己另外放的紧张音乐。</summary>
    private static readonly List<AudioSource> hushed = new();

    private static void ForgetWanted()
    {
        wantedCue = null;
        wantedCueByBoss = false;
        wantedSnapshot = null;
        wantedSnapshotByBoss = false;
    }

    private static void NoteCue(MusicCue? cue, bool fromScene)
    {
        if (cue == null || fromScene && wantedCueByBoss)
        {
            return;
        }
        wantedCue = cue;
        wantedCueByBoss = !fromScene;
    }

    private static void NoteSnapshot(AudioMixerSnapshot snapshot, bool fromScene)
    {
        if (fromScene && wantedSnapshotByBoss || !StillFighting)
        {
            return;
        }
        wantedSnapshot = snapshot;
        wantedSnapshotByBoss = !fromScene;
    }

    /// <summary>直接切的快照（不经过 AudioManager）记一下；AudioManager 自己切的在 ApplyMusicSnapshot 那里已经记过。</summary>
    private static void NoteTransition(AudioMixerSnapshot snapshot)
    {
        if (!ReferenceEquals(snapshot, wantedSnapshot) && StillFighting && Requester() != typeof(AudioManager))
        {
            NoteSnapshot(snapshot, fromScene: false);
        }
    }

    /// <summary>这个 Boss 的音乐归场地管。曲子还没读好（或读不了）不算，照放原曲。</summary>
    private static bool ArenaPlays(BossDef boss) => Mode == BossMusicMode.AllBosses && Ready && !boss.MusicOwn;

    /// <summary>现在场地管着音乐：别处要换曲、切快照都不放行。</summary>
    internal static bool ArenaOwns(AudioManager am)
    {
        ModeController? mc = ModeController.Instance;
        if (mc == null)
        {
            return false;
        }
        // 打赢了正在离场：旧场景迟到的停乐、静音不算，一直放到下一个房间接手（下一场有专属曲、去休息点、回大厅都一样）。
        if (mc.InVictoryTransition && Mode == BossMusicMode.AllBosses && IsSwap(am.CurrentMusicCue) && arenaLetGo != mc.FightSerial)
        {
            return true;
        }
        if (!InFight(out BossDef boss, out _) || !ArenaPlays(boss))
        {
            return false;
        }
        // 出发了、人还在大厅：大厅的音乐照放，到了战场再管。上一场就在放的一路都不让断。
        return arenaLetGo != mc.FightSerial
            && (mc.State != LoomState.ToFight || IsSwap(am.CurrentMusicCue) || InFightScene(SceneName()));
    }

    private static void HoldCue(MusicCue raw)
    {
        MusicCue? cue = raw.ResolveAlternatives();
        if (StillFighting)
        {
            NoteCue(cue, CalledBy(typeof(CustomSceneManager)));
        }
        ModeController mc = ModeController.Instance!;
        GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: {(cue != null ? cue.name : raw.name)} 不放，场地在放神居战斗曲 / held, the arena plays the Godhome battle music（{mc.CurrentBoss?.Id ?? "-"}，{mc.State}，{SceneName()}）");
    }

    /// <summary>在这一场自己的场景里、还没打赢：这时要的曲子、快照才是改设置时要恢复的。</summary>
    private static bool StillFighting =>
        ModeController.Instance is { InVictoryTransition: false, State: LoomState.ToFight or LoomState.Fight } && InFightScene(SceneName());

    /// <summary>直接切音乐快照：返回 true = 挡掉。游戏自己的（暂停菜单、退回标题）放行。</summary>
    private static bool HoldTransition(AudioMixerSnapshot snapshot)
    {
        Type? by = Requester();
        if (by == typeof(GameManager) || by == typeof(UIManager))
        {
            return false;
        }
        if (by != typeof(AudioManager))
        {
            NoteSnapshot(snapshot, fromScene: false);
        }
        return true;
    }

    /// <summary>谁要切的快照：调用栈里从这里往外，第一个不是混音器、补丁的类（协程、lambda 算它外面那个类）。</summary>
    private static Type? Requester()
    {
        try
        {
            StackFrame[]? frames = new StackTrace(2, false).GetFrames();
            for (int i = 0; frames != null && i < frames.Length && i < 12; i++)
            {
                Type? t = frames[i].GetMethod()?.DeclaringType;
                while (t?.DeclaringType != null)
                {
                    t = t.DeclaringType;
                }
                // Harmony 生成的方法没有所属的类。
                if (t != null && t != typeof(GodhomeMusic) && t != typeof(GodhomeMusicTransitionPatch)
                    && t != typeof(AudioMixerSnapshot) && t != typeof(AudioMixerExtensions))
                {
                    return t;
                }
            }
        }
        catch (Exception)
        {
            // 取不到调用栈：当场景里的。
        }
        return null;
    }

    /// <summary>每帧（ModeController.Update）：进了战场就把神居战斗曲放起来；已经在放就接着放。</summary>
    internal static void ArenaTick(ModeController mc)
    {
        try
        {
            AudioManager? am = GameManager.SilentInstance?.AudioManager;
            if (am == null)
            {
                return;
            }
            if (mc.State is LoomState.Lobby or LoomState.Rest)
            {
                FadeLeftover(am);
                return;
            }
            leftoverAt = -1f;
            leftoverFading = false;
            if (mc.State != LoomState.Fight || !ArenaOwns(am) || !InFightScene(SceneName()))
            {
                return;
            }
            int serial = mc.FightSerial;
            if (IsSwap(am.CurrentMusicCue))
            {
                if (arenaSerial != serial)
                {
                    arenaSerial = serial;
                    arenaDownAt = -1f;
                    HushTension();
                    // 同一首再交一次：游戏不重放，只把曲子占着的场景换成现在这个，上一个战场才卸得掉（AudioManager.SetSoundCue）。
                    PlayOurs(am);
                    // 平时本来就是这个快照。上一个房间正在把它淡掉就出发了，要拉回来（Codex 审查）。
                    SnapshotOurs(am, "Normal", ArenaFadeIn);
                    GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 神居战斗曲接着放 / the Godhome battle music keeps playing（{mc.CurrentBoss!.Id}）");
                }
                return;
            }
            bool sequence = mc.Run != null;
            if (arenaSerial != serial || arenaDownAt < 0f)
            {
                arenaSerial = serial;
                arenaDownAt = Time.unscaledTime;
                HushTension();
                if (sequence)
                {
                    SnapshotOurs(am, "Silent", ArenaFadeOut);
                }
            }
            if (sequence && Time.unscaledTime - arenaDownAt < ArenaFadeOut)
            {
                return;
            }
            arenaDownAt = -1f;
            string was = am.CurrentMusicCue != null ? am.CurrentMusicCue.name : "-";
            PlayOurs(am);
            SnapshotOurs(am, "Normal", sequence ? ArenaFadeIn : 0f);
            GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 场地起播神居战斗曲 / the arena starts the Godhome battle music（{mc.CurrentBoss!.Id}，{was} → {(am.CurrentMusicCue != null ? am.CurrentMusicCue.name : "-")}）");
        }
        catch (Exception e)
        {
            GodhomePlugin.Log.LogWarning($"[Godhome] 场地音乐出错 / arena music failed: {e.Message}");
        }
    }

    /// <summary>回到大厅、到了休息点：房间没有自己的音乐（没装前作时的圣所之类）就把神居战斗曲淡掉。有的话进场时已经换掉了。</summary>
    private static void FadeLeftover(AudioManager am)
    {
        if (!arenaPlaying || !IsSwap(am.CurrentMusicCue))
        {
            arenaPlaying = false;
            leftoverAt = -1f;
            leftoverFading = false;
            return;
        }
        if (leftoverAt < 0f)
        {
            leftoverAt = Time.unscaledTime;
            return;
        }
        float t = Time.unscaledTime - leftoverAt;
        if (t >= LeftoverWait && !leftoverFading)
        {
            leftoverFading = true;
            SnapshotOurs(am, "Silent", LeftoverFade);
        }
        if (t >= LeftoverWait + LeftoverFade)
        {
            am.StopAndClearMusic();
            GodhomePlugin.Log.LogInfo("[Godhome] 音乐 / music: 这个房间没有自己的音乐，神居战斗曲停下 / this room has no music of its own; the Godhome battle music stops");
        }
    }

    private static void PlayOurs(AudioManager am)
    {
        ours = true;
        try
        {
            am.ApplyMusicCue(EnsureSwap(), 0f, 0f, applySnapshot: false);
            arenaPlaying = true;
        }
        finally
        {
            ours = false;
        }
    }

    private static void SnapshotOurs(AudioManager am, string name, float over)
    {
        AudioMixerSnapshot s = MusicMixer(am).FindSnapshot(name);
        if (s == null)
        {
            return;
        }
        ours = true;
        try
        {
            am.ApplyMusicSnapshot(s, 0f, over);
        }
        finally
        {
            ours = false;
        }
    }

    /// <summary>打到一半把设置从“全部”改掉（包括正在淡出、还没换上的时候）：场地不再管，曲子和音乐快照恢复成场景、Boss 最后要的那个。</summary>
    private static void ArenaHandBack(AudioManager am)
    {
        arenaSerial = -1;
        arenaDownAt = -1f;
        arenaPlaying = false;
        foreach (AudioSource a in hushed.Where(a => a != null))
        {
            a.mute = false;
        }
        hushed.Clear();
        GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: 设置改成 {Mode}，场地不再管，恢复 / setting switched to {Mode}, the arena hands the music back: {(wantedCue != null ? wantedCue.name : "-")} {(wantedSnapshot != null ? wantedSnapshot.name : "-")}");
        if (wantedCue != null)
        {
            // “神居”下这首也要换的，BeforeApplyMusicCue 会再换成神居战斗曲，接着放。
            Play(am, wantedCue);
        }
        else if (IsSwap(am.CurrentMusicCue))
        {
            // 场景、Boss 都还没要过曲子：停下来，等它们自己放。
            am.StopAndClearMusic();
        }
        AudioMixerSnapshot back = wantedSnapshot != null ? wantedSnapshot : MusicMixer(am).FindSnapshot("Normal");
        if (back == null)
        {
            return;
        }
        // 走 AudioManager：它记着的当前快照也要换回来，不然之后音乐标记一更新又切回去（Codex 审查）。
        reapplying = true;
        try
        {
            am.ApplyMusicSnapshot(back, 0f, 0f);
        }
        finally
        {
            reapplying = false;
        }
    }

    /// <summary>
    /// 有的 Boss 在 MusicCue 以外自己放一层紧张音乐（伏特维姆的 Audio Tension，直接接在音乐音量上，切快照管不到它），
    /// 会和神居战斗曲叠在一起：静音，改掉设置时放开。靠触发区响的那些 FightAudio.MuteTension 已经静了。
    /// </summary>
    private static void HushTension()
    {
        hushed.Clear();
        foreach (AudioSource a in UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (!a.mute && a.name.IndexOf("Tension", StringComparison.Ordinal) >= 0 && InFightScene(a.gameObject.scene.name ?? ""))
            {
                a.mute = true;
                hushed.Add(a);
            }
        }
        if (hushed.Count > 0)
        {
            GodhomePlugin.Log.LogInfo($"[Godhome] 音乐 / music: Boss 自己放的紧张音乐静音 / the boss's own tension music muted（{string.Join("，", hushed.Select(a => a.name))}）");
        }
    }

    /// <summary>正在退回标题：这一场不再管，游戏要停就停。</summary>
    internal static void LetGo(ModeController mc) => arenaLetGo = mc.FightSerial;

    /// <summary>没退成（存档失败，游戏留在原地）：接着管。</summary>
    internal static void TakeBack() => arenaLetGo = -1;

    private static readonly AccessTools.FieldRef<AudioManager, bool> ForceMusicUpdate =
        AccessTools.FieldRefAccess<AudioManager, bool>("forceMusicUpdate");

    /// <summary>AudioManager.TransitionToCurrentMusic 的前缀：场地管着音乐时不按音乐标记混。要更新的标志照原版清掉，不然每帧都来问。</summary>
    internal static bool BeforeMarkers(AudioManager am)
    {
        if (!ArenaOwns(am))
        {
            return true;
        }
        ForceMusicUpdate(am) = false;
        return false;
    }
}

/// <summary>音乐标记（MusicSnapshotMarker，按人的位置混合快照）：场地管着音乐时不混。</summary>
[HarmonyPatch(typeof(AudioManager), "TransitionToCurrentMusic")]
internal static class GodhomeMusicMarkerPatch
{
    private static bool Prefix(AudioManager __instance) => GodhomeMusic.BeforeMarkers(__instance);
}
