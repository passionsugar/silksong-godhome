using System.Collections;
using System.Linq;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace Godhome;

/// <summary>[Godhome] 在前作屋顶平台上接回原拉杆发来的 Cut 消息，并恢复当前存档已放下的平台。</summary>
internal sealed class Hk1RoofPlatform : MonoBehaviour
{
    private PlayMakerFSM lever = null!;
    private bool opened;

    internal static void Prepare(GameObject[] roots)
    {
        GameObject? button = roots.FirstOrDefault(r => r.name == "gg_roof_lever");
        PlayMakerFSM? control = button?.GetComponents<PlayMakerFSM>().FirstOrDefault(f => f.FsmName == "Switch Control");
        PlayMakerFSM? cut = button?.GetComponents<PlayMakerFSM>().FirstOrDefault(f => f.FsmName == "Cut Vine Plat");
        GameObject? platform = cut?.FsmVariables.FindFsmGameObject("Vine Plat Cut")?.Value;
        if (control == null || platform == null || platform.name != "GG Fall Platform")
        {
            GodhomePlugin.Log.LogWarning("[Godhome] 屋顶拉杆找不到平台 / roof shortcut: could not bind the lever to its platform");
            return;
        }
        if (platform.GetComponent<Hk1RoofPlatform>() != null)
        {
            return;
        }
        platform.AddComponent<Hk1RoofPlatform>().lever = control;
        // 前作 Idle 从武器的 damages_enemy FSM 读 attackType；丝之歌的针击走 IHitResponder，由下方的拉杆组件接手。
        foreach (var action in control.Fsm.GetState("Idle").Actions.OfType<ReceivedDamage>())
        {
            action.Enabled = false;
        }
        control.gameObject.AddComponent<Hk1RoofLever>().Control = control;
    }

    private IEnumerator Start()
    {
        // 等 PersistentBoolItem 在 Start 里恢复拉杆；旧档若已经击中过拉杆、平台没落下来，这里一起补上。
        yield return null;
        var activated = lever.FsmVariables.FindFsmBool("Activated");
        if (!opened && (GodhomePlugin.Instance.Records.RoofShortcutOpened || activated?.Value == true))
        {
            RestoreLanded();
            opened = true;
            GodhomePlugin.Instance.Records.RoofShortcutOpened = true;
            if (activated != null)
            {
                activated.Value = true;
            }
            lever.SetState("Activated");
        }
    }

    // 前作 Cut Vine Plat 状态机用 SendMessageV2 按名字调用这个方法。
    public void Cut()
    {
        if (opened)
        {
            return;
        }
        opened = true;
        VinePlatform vine = GetComponent<VinePlatform>();
        if (vine != null)
        {
            vine.CutDown();
        }
        else
        {
            RestoreLanded();
        }
        GodhomePlugin.Instance.Records.RoofShortcutOpened = true;
        ModeController.Instance?.SaveNow("屋顶捷径 / roof shortcut");
    }

    private void RestoreLanded()
    {
        // 落点已有第二块带实心碰撞体的平台，照 VinePlatform.OnStartActivated 切换即可。
        transform.Find("Plat Sprite").gameObject.SetActive(false);
        transform.Find("Activated Plat").gameObject.SetActive(true);
        GetComponent<Collider2D>().enabled = false;
        transform.Find("Landing Box").gameObject.SetActive(false);
    }
}

/// <summary>[Godhome] 将丝之歌的针击交给前作拉杆自己的开关流程。</summary>
internal sealed class Hk1RoofLever : MonoBehaviour, IHitResponder
{
    internal PlayMakerFSM Control = null!;

    public IHitResponder.HitResponse Hit(HitInstance hit)
    {
        if (!hit.IsFirstHit || !hit.IsNailDamage || Control.ActiveStateName != "Idle"
            || ModeController.Instance?.State != LoomState.Lobby)
        {
            return IHitResponder.Response.None;
        }
        Control.SetState("Player Data?");
        return IHitResponder.Response.GenericHit;
    }
}
