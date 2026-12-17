using HarmonyLib;

namespace TitularRoyalty.Patches;

/// <summary>Keeps title thoughts in sync with vanilla title changes.</summary>
[HarmonyPatch(typeof(Pawn_RoyaltyTracker), nameof(Pawn_RoyaltyTracker.SetTitle))]
public static class Patch_PawnRoyaltyTracker_SetTitle
{
    /// <summary>Invalidates the holder cache after a player faction title change.</summary>
    [HarmonyPostfix]
    public static void Postfix(Faction faction)
    {
        if (faction == Faction.OfPlayerSilentFail)
        {
            TitleThoughtUtility.Notify_TitlesChanged();
        }
    }
}
