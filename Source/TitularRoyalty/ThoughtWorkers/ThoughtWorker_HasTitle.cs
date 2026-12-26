namespace TitularRoyalty.ThoughtWorkers;

/// <summary>Calculates the mood effect of holding a player title.</summary>
public class ThoughtWorker_HasTitle : ThoughtWorker
{
    /// <summary>Selects a thought stage from the holder’s tier.</summary>
    protected override ThoughtState CurrentStateInternal(Pawn p)
    {
        return p?.Faction == Faction.OfPlayer && p.GetPlayerTitle() is { } titleDef
            ? TitleThoughtUtility.ThoughtStateForTitle(titleDef)
            : ThoughtState.Inactive;
    }
}
