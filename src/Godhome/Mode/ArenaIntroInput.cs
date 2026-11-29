using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;

namespace Godhome;

/// <summary>[Godhome] Boss 开场演出持有动作期间锁住玩家输入，离开该状态时交还。</summary>
internal sealed class ArenaIntroInput : FsmStateAction
{
    private static readonly HashSet<ArenaIntroInput> held = new();
    private static int generation;
    private readonly int fight = generation;
    private HeroController? hero;

    public override void OnEnter()
    {
        // 转场期间旧场景的 FSM 还能再走一步，只在当前战场接管输入。
        if (fight == generation && HeroController.SilentInstance is HeroController current && current != null)
        {
            hero = current;
            hero.AddInputBlocker(this);
            held.Add(this);
        }
        // 由原来的动画动作决定何时发 FINISHED，输入锁随状态一起释放。
        Finish();
    }

    public override void OnExit()
    {
        if (hero != null)
        {
            hero.RemoveInputBlocker(this);
        }
        hero = null;
        held.Remove(this);
    }

    internal static void ReleaseAll()
    {
        // 放弃战斗时可能先清理场地，之后旧状态才收到 OnExit。
        generation++;
        foreach (var action in held.ToArray())
        {
            action.OnExit();
        }
    }
}
