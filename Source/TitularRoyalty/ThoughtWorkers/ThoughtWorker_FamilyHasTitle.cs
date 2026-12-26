namespace TitularRoyalty.ThoughtWorkers;

/// <summary>Calculates the mood effect of having titled close relatives.</summary>
public class ThoughtWorker_FamilyHasTitle : ThoughtWorker
{
    /// <summary>Uses the highest tier held by an eligible relative.</summary>
    protected override ThoughtState CurrentStateInternal(Pawn p)
    {
        if (p?.Faction != Faction.OfPlayer)
            return ThoughtState.Inactive;

        PlayerTitleDef bestTitle = null;

        foreach (Pawn otherPawn in TitleThoughtUtility.TitledPlayerPawnsForReading)
        {
            if (otherPawn.Faction != Faction.OfPlayer || !TitleThoughtUtility.PawnIsCloseFamily(p, otherPawn) ||
                otherPawn.GetPlayerTitle() is not { } titleDef)
            {
                continue;
            }

            if (bestTitle == null || titleDef.titleTier > bestTitle.titleTier)
            {
                bestTitle = titleDef;
            }
        }

        return bestTitle == null
            ? ThoughtState.Inactive
            : TitleThoughtUtility.ThoughtStateForTitle(bestTitle);
    }
}
