using HarmonyLib;
using RimWorld.QuestGen;
// ReSharper disable InconsistentNaming

namespace TitularRoyalty.Patches;

/// <summary>Filters quest candidates for roles requiring faction royalty.</summary>
[HarmonyPatch]
public static class Patch_PreventSameFactionQuests
{
    /// <summary>Excludes player pawns when this quest node requires a titled pawn.</summary>
    [HarmonyPatch(typeof(QuestNode_GetPawn), "IsGoodPawn")]
    [HarmonyPostfix]
    private static void IsGoodPawn_Postfix(ref bool __result, QuestNode_GetPawn __instance, Pawn pawn, Slate slate)
    {
        // May have to change this if it pops up in events with other conditions but it seems hospitality_joiners is the only one with problems and this is what that uses
        if (__instance.mustHaveRoyalTitleInCurrentFaction.GetValue(slate))
        {
            bool? isPlayerFaction = pawn.Faction?.def.isPlayer;
            if (isPlayerFaction == true)
            {
                __result = false;
            }
        }

    }
}
