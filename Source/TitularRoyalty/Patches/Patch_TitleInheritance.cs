using HarmonyLib;
using System.Reflection;
// ReSharper disable InconsistentNaming

namespace TitularRoyalty.Patches;

/// <summary>Preserves vanilla heir selection and replaces the deferred player title award.</summary>
[HarmonyPatch]
public static class Patch_TitleInheritance
{
    /// <summary>Locates the deferred inheritance callback by its captured royal title.</summary>
    private static MethodBase TargetMethod() => typeof(Pawn_RoyaltyTracker)
        .GetNestedTypes(BindingFlags.NonPublic)
        .SelectMany(AccessTools.GetDeclaredMethods)
        .Single(method => method.Name.StartsWith("<Notify_PawnKilled>") &&
            AccessTools.Field(method.DeclaringType, "titleLocal")?.FieldType == typeof(RoyalTitle));

    /// <summary>Transfers the exact player title and lets other factions use vanilla favor.</summary>
    private static bool Prefix(RoyalTitle ___titleLocal, RoyalTitleInheritanceOutcome ___outcome)
    {
        if (___titleLocal.faction != Faction.OfPlayer || ___titleLocal.def is not PlayerTitleDef title)
            return true;
        
        if (___outcome.FoundHeir && !___outcome.heirTitleHigher)
        {
            ___outcome.heir.GrantPlayerTitle(title);
            ___titleLocal.wasInherited = true;
        }
        return false;
    }
}
