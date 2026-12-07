using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;

namespace Godhome;

/// <summary>Only force existing native BlackThreadState components in Pantheon 5.</summary>
internal static class P5LostBosses
{
    private static readonly HashSet<string> Supported = new(StringComparer.Ordinal)
    {
        "moss_mother_duo", "skull_tyrant", "savage_beastfly_2",
        "moorwing", "last_judge", "lugoli", "lost_garmond",
    };

    internal static bool Enabled(string? pantheon, string? boss) =>
        pantheon == "p5" && boss != null && Supported.Contains(boss);

    internal static bool IsTarget(BlackThreadState state)
    {
        ModeController? mode = ModeController.Instance;
        BossDef? boss = mode?.CurrentBoss;
        return mode?.FightLoading == true && boss != null
            && Enabled(mode.Run?.Def.Id, boss.Id)
            && state.gameObject.scene.name == boss.Scene
            && boss.BossObjects.Contains(state.gameObject.name.Replace("(Clone)", "").Trim());
    }
}

[HarmonyPatch(typeof(BlackThreadState), "SetupThreaded")]
internal static class P5LostSetupPatch
{
    // Run the game's own setup, including its HP multiplier, effects, and attacks.
    // No component is added to a boss that has no native lost form.
    private static void Prefix(BlackThreadState __instance, ref bool ___force, ref bool ___startThreaded)
    {
        if (P5LostBosses.IsTarget(__instance))
        {
            ___force = true;
            ___startThreaded = true;
        }
    }
}
