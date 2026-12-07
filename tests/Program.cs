using System;
using System.Reflection;
using System.IO;
using System.Linq;
using System.Text.Json;
using Godhome;

static class Program
{
    static int checks;
    static void Check(bool value, string reason)
    {
        checks++;
        if (!value) throw new Exception(reason);
    }
    static void Main()
    {
        var mode = new ModeController { FightLoading = true,
            Run = new Run { Def = new Def { Id = "p5" } },
            CurrentBoss = new BossDef { Id = "moss_mother_duo", Scene = "Weave_03", BossObjects = ["Mossbone Mother A", "Mossbone Mother B"] } };
        ModeController.Instance = mode;
        var native = new BlackThreadState();
        native.gameObject.scene.name = "Weave_03";
        foreach (var name in mode.CurrentBoss.BossObjects)
        {
            native.gameObject.name = name;
            Check(P5LostBosses.IsTarget(native), "Both native twin bosses must convert.");
        }
        native.gameObject.name = "Mossbone Mother A(Clone)";
        Check(P5LostBosses.IsTarget(native), "Spawned boss copies must convert.");
        native.gameObject.name = "MossBone Fly";
        Check(!P5LostBosses.IsTarget(native), "Ordinary scene enemies must not convert.");
        native.gameObject.name = "Mossbone Mother A";
        native.gameObject.scene.name = "OtherScene";
        Check(!P5LostBosses.IsTarget(native), "Same-name actors in another scene must not convert.");
        native.gameObject.scene.name = "Weave_03";
        mode.FightLoading = false;
        Check(!P5LostBosses.IsTarget(native), "Rest and lobby must not convert actors.");
        mode.FightLoading = true;
        foreach (var id in new[] { "p1", "p2", "p3", "p4" })
        {
            mode.Run.Def.Id = id;
            Check(!P5LostBosses.IsTarget(native), "Other pantheons must not convert actors.");
        }
        mode.Run = null;
        Check(!P5LostBosses.IsTarget(native), "Statue fights must not convert actors.");
        mode.Run = new Run { Def = new Def { Id = "p5" } };
        mode.CurrentBoss.Id = "widow";
        Check(!P5LostBosses.IsTarget(native), "Bosses with no native form must not convert.");
        mode.CurrentBoss.Id = "moss_mother_duo";
        var prefix = typeof(P5LostSetupPatch).GetMethod("Prefix", BindingFlags.Static | BindingFlags.NonPublic)!;
        object[] args = [native, false, false];
        prefix.Invoke(null, args);
        Check((bool)args[1] && (bool)args[2], "Native setup must force an immediate lost form.");
        mode.Run = null;
        args = [native, false, false];
        prefix.Invoke(null, args);
        Check(!(bool)args[1] && !(bool)args[2], "Unrelated native setup must keep its flags.");
        ModeController.Instance = null;
        Check(!P5LostBosses.IsTarget(native), "Title screen must be inert.");
        using var routes = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "pantheons.json")));
        var p5 = routes.RootElement.GetProperty("pantheons").EnumerateArray().Single(p => p.GetProperty("id").GetString() == "p5");
        var fights = p5.GetProperty("bosses").EnumerateArray().Select(b => b.GetString()!).ToArray();
        string[] originalEncounters = ["lace_1", "garmond_zaza", "lace_2", "lost_garmond", "lost_lace"];
        Check(fights.Where(originalEncounters.Contains).SequenceEqual(originalEncounters), "Keep each original Lace and Garmond encounter once, in its original order.");
        Check(fights.Length == 45, "Keep 45 P5 fights.");
        Check(p5.GetProperty("rests").EnumerateArray().Select(r => r.GetInt32()).SequenceEqual(new[] { 6, 12, 18, 24, 30, 35, 40 }), "Keep all original rest points.");
        Check(p5.GetProperty("requires").EnumerateArray().Select(r => r.GetString()).SequenceEqual(new[] { "p1", "p2", "p3", "p4" }), "Keep original unlock requirements.");
        foreach (var id in new[] { "lace_1", "lace_2", "garmond_zaza" })
            Check(!P5LostBosses.Enabled("p5", id), "Ordinary Lace and Garmond encounters must keep their original forms.");
        Console.WriteLine($"PASS: {checks} scope and route regression checks.");
    }
}

// Small Unity stand-ins exercise selection without launching the game or creating saves.
class BlackThreadState { public Actor gameObject = new(); }
class Actor { public string name = ""; public Scene scene = new(); }
class Scene { public string name = ""; }
namespace Godhome
{
    class ModeController { public static ModeController? Instance; public bool FightLoading; public Run? Run; public BossDef? CurrentBoss; }
    class Run { public Def Def = new(); }
    class Def { public string Id = ""; }
    class BossDef { public string Id = ""; public string Scene = ""; public string[] BossObjects = []; }
}
namespace HarmonyLib
{
    [AttributeUsage(AttributeTargets.Class)]
    class HarmonyPatch : Attribute { public HarmonyPatch(Type type, string method) { } }
}
