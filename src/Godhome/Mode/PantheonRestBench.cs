using HutongGames.PlayMaker;
using UnityEngine;

namespace Godhome;

/// <summary>[Godhome] 连战休息椅坐稳后补给并清除蛆水，保留大厅的存档落点。</summary>
internal sealed class PantheonRestBench : MonoBehaviour
{
    private PlayMakerFSM bench = null!;
    private SylphsongEffects? effects;
    private bool seated;
    private float nextSilk;

    // 备用房间也是剧情存档的长椅。只在连战休息时、PlayMaker 复制模板之后修改这次加载的实例。
    internal static void Configure(PlayMakerFSM pm)
    {
        var mode = ModeController.Instance;
        if (mode?.Run == null || mode.State is not (LoomState.ToRest or LoomState.Rest)
            || pm.FsmName != "Bench Control" || !GodhomeSave.IsGodhome(GameManager.UnsafeInstance))
        {
            return;
        }
        string room = pm.gameObject.scene.name;
        bool spa = room == Hk1Lobby.Spa;
        if (!spa && room != PantheonCatalog.RestScene)
        {
            return;
        }
        // 前作长椅可能尚未启动 FSM，这时也要先关掉序列化的复活点开关。
        if (!spa && !pm.Fsm.Initialized)
        {
            return;
        }
        var respawn = pm.FsmVariables.FindFsmBool("Set Respawn");
        if (respawn != null)
        {
            respawn.Value = false;
        }
        if (!spa)
        {
            // 本作长椅自带 Eva Heal；保留原版的坐下效果，只禁用登记复活点和存档的动作。
            var save = pm.Fsm.GetState("Save Game");
            if (save != null)
            {
                foreach (FsmStateAction action in save.Actions)
                {
                    if (action is global::SaveGame)
                    {
                        action.Enabled = false;
                    }
                }
            }
        }
        if (pm.GetComponent<PantheonRestBench>() == null)
        {
            var rest = pm.gameObject.AddComponent<PantheonRestBench>();
            rest.bench = pm;
            if (spa)
            {
                rest.effects = pm.gameObject.AddComponent<SylphsongEffects>();
            }
        }
    }

    private void Update()
    {
        var mode = ModeController.Instance;
        PlayerData pd = PlayerData.instance;
        if (mode?.State != LoomState.Rest || mode.Run == null || pd == null || !pd.atBench || !bench.isActiveAndEnabled
            || !GodhomeSave.IsGodhome(pd) || bench.ActiveStateName == "Get Off")
        {
            if (seated)
            {
                effects?.End(false);
                seated = false;
            }
            return;
        }
        if (!seated)
        {
            if (bench.ActiveStateName != "Resting")
            {
                return;
            }
            seated = true;
            RunToolSupply.RefillAtRest(pd);
            var hero = HeroController.SilentInstance;
            if (hero != null && hero.cState.isMaggoted)
            {
                hero.SetIsMaggoted(false);
            }
            nextSilk = Time.time + 1.26f;
        }
        // 前作长椅没有 Eva Heal，照本作风灵谣的起效延迟、间隔和丝上限补回。
        if (effects != null && pd.HasBoundCrestUpgrader && Time.time >= nextSilk && pd.silk < pd.CurrentSilkMax
            && HeroController.SilentInstance is { } hornet)
        {
            nextSilk = Time.time + 0.26f;
            hornet.AddSilk(1, false);
            effects.Pulse(hornet.transform);
            if (pd.silk >= pd.CurrentSilkMax)
            {
                effects.End(true);
            }
        }
    }
}
