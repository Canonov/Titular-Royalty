using HarmonyLib;
// ReSharper disable InconsistentNaming

namespace TitularRoyalty.Patches;

/// <summary>Don't check conceited for expectations of player titles</summary>
[HarmonyPatch(typeof(ExpectationsUtility), nameof(ExpectationsUtility.CurrentExpectationFor), typeof(Pawn))]
public static class Patch_TitleExpectations
{
    [HarmonyInfix(typeof(RoyalTitle), nameof(RoyalTitle.conceited), InnerTargetKind.FieldRead)]
    [HarmonyPostfix]
    private static void Conceited_Postfix(RoyalTitle __instance, ref bool __result)
    {
        if (__instance.def is PlayerTitleDef title && __instance.faction == Faction.OfPlayer)
            __result = __instance.pawn.GetPlayerTitle() == title;
    }
}
