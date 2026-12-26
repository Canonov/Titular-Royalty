using System.Diagnostics.CodeAnalysis;

namespace TitularRoyalty;

/// <summary>Caches titled colonists and resolves family relations and tier-based thought stages.</summary>
public static class TitleThoughtUtility
{
    private const int TitledPlayerPawnsCacheTicks = 250;

    private static readonly HashSet<PawnRelationDef> CloseFamilyRelations =
    [
        PawnRelationDefOf.Parent,
        PawnRelationDefOf.Child,
        PawnRelationDefOf.Sibling,
        PawnRelationDefOf.HalfSibling,
        PawnRelationDefOf.Spouse,
        PawnRelationDefOf.Fiance,
        PawnRelationDefOf.Lover
    ];

    private static readonly List<Pawn> TitledPlayerPawns = [];
    private static int titledPlayerPawnsCacheTick = -999999;

    public static List<Pawn> TitledPlayerPawnsForReading
    {
        get
        {
            var ticksGame = Find.TickManager?.TicksGame ?? 0;
            if (ticksGame - titledPlayerPawnsCacheTick >= TitledPlayerPawnsCacheTicks) 
                RebuildTitledPlayerPawnsCache(ticksGame);

            return TitledPlayerPawns;
        }
    }
    
    public static void Notify_TitlesChanged()
    {
        // Forces the next family thought check to rebuild cache
        titledPlayerPawnsCacheTick = -999999;
    }
    
    public static ThoughtState ThoughtStateForTitle(PlayerTitleDef titleDef)
    {
        return ThoughtState.ActiveAtStage((int)titleDef.titleTier);
    }
    
    public static bool PawnIsCloseFamily(Pawn pawn, Pawn otherPawn)
    {
        if (pawn == null || otherPawn == null || pawn == otherPawn)
        {
            return false;
        }

        return pawn.GetRelations(otherPawn)
            .Any(relation => CloseFamilyRelations.Contains(relation));
    }
    
    private static void RebuildTitledPlayerPawnsCache(int ticksGame)
    {
        TitledPlayerPawns.Clear();
        titledPlayerPawnsCacheTick = ticksGame;

        foreach (Pawn pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists.Where(pawn =>
                     pawn.Faction == Faction.OfPlayer && pawn.GetPlayerTitle() != null))
        {
            TitledPlayerPawns.Add(pawn);
        }
    }
}
