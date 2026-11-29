using HutongGames.PlayMaker;

namespace Godhome;

/// <summary>[Godhome] 前作大厅的存档椅只记插件槽的落点，游戏存档写回本作长椅。</summary>
internal sealed class Hk1SaveBench : FsmStateAction
{
    public override void OnEnter()
    {
        GameManager gm = GameManager.UnsafeInstance;
        string room = Owner.scene.name;
        // 只登记三个大厅里的存档椅，连战温泉里的长椅只供休息。
        if (GodhomeSave.IsGodhome(gm) && Hk1Lobby.IsHub(room) && Owner.name == Hk1Lobby.BenchMarker(room)
            && !SaveGuard.Active && ModeController.Instance?.State == LoomState.Lobby)
        {
            GodhomePlugin.Instance.Records.HubBenchScene = room;
            GodhomeSave.SetLobbyCheckpoint(gm.playerData);
            ModeController.Instance.SaveNow($"大厅长椅 / hub bench {room}@{Owner.name}");
        }
        Finish();
    }
}
