using HarmonyLib;

namespace TitularRoyalty.Patches;

/// <summary>Extends temporary work restrictions for all holders without changing other royalty rules.</summary>
[HarmonyPatch(typeof(Pawn))]
internal static class Patch_TitleWork
{
    [HarmonyPrefix, HarmonyPatch(nameof(Pawn.Notify_DisabledWorkTypesChanged))]
    private static void Invalidate(Pawn __instance) => TitleWorkUtility.Invalidate(__instance);

    [HarmonyPostfix, HarmonyPatch(nameof(Pawn.CombinedDisabledWorkTags), MethodType.Getter)]
    private static void Tags(Pawn __instance, ref WorkTags __result)
    {
        if (TitleWorkUtility.For(__instance) is { } restrictions) __result |= restrictions.Tags;
    }

    [HarmonyPrefix, HarmonyPatch(nameof(Pawn.GetDisabledWorkTypes))]
    private static void BeforeTypes(bool permanentOnly, List<WorkTypeDef> ___cachedDisabledWorkTypes, out bool __state) =>
        __state = !permanentOnly && (___cachedDisabledWorkTypes == null || Scribe.mode != LoadSaveMode.Inactive);

    /// <summary>Merge into the temporary list only when RimWorld builds its cache.</summary>
    [HarmonyPostfix, HarmonyPatch(nameof(Pawn.GetDisabledWorkTypes))]
    private static void Types(Pawn __instance, bool __state, List<WorkTypeDef> __result)
    {
        if (!__state || TitleWorkUtility.For(__instance) is not { } restrictions) return;
        foreach (WorkTypeDef work in restrictions.Types)
            if (!__result.Contains(work)) __result.Add(work);
    }

    [HarmonyPostfix, HarmonyPatch(nameof(Pawn.GetReasonsForDisabledWorkType))]
    private static void Reason(Pawn __instance, WorkTypeDef workType, List<string> __result)
    {
        if (TitleWorkUtility.For(__instance)?.Types.Contains(workType) != true) return;
        RoyalTitle title = __instance.royalty.GetCurrentTitleInFaction(Faction.OfPlayer);
        string reason = "WorkDisabledByRoyalTitle".Translate(title.Label);
        if (!__result.Contains(reason)) __result.Add(reason);
    }

    [HarmonyPostfix, HarmonyPatch(typeof(ChoiceLetter_GrowthMoment), nameof(ChoiceLetter_GrowthMoment.MakeChoices))]
    private static void RefreshPassions(ChoiceLetter_GrowthMoment __instance)
    {
        if (__instance.pawn?.PlayerTitle?.RestrictsWork == true)
            __instance.pawn.Notify_DisabledWorkTypesChanged();
    }
}
