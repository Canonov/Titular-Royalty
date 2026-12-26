namespace TitularRoyalty.ThoughtWorkers;

/// <summary>Calculates a colonist’s opinion of another titled pawn.</summary>
public class ThoughtWorker_TitledPawnOpinion : ThoughtWorker
{
    /// <summary>Selects the other pawn’s tier and excludes self-opinion.</summary>
    protected override ThoughtState CurrentSocialStateInternal(Pawn p, Pawn otherPawn)
    {
        if (p == otherPawn || p?.Faction != Faction.OfPlayer)
            return ThoughtState.Inactive;

        return otherPawn?.Faction == Faction.OfPlayer && otherPawn.GetPlayerTitle() is { } titleDef
            ? TitleThoughtUtility.ThoughtStateForTitle(titleDef)
            : ThoughtState.Inactive;
    }
}
