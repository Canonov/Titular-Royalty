using System.Runtime.CompilerServices;

namespace TitularRoyalty.Titles;

/// <summary>Evaluates player-title restrictions independently of vanilla conceit and other incapabilities.</summary>
public static class TitleWorkUtility
{
    public sealed record WorkRestrictions(List<WorkTypeDef> Types, WorkTags Tags);

    private static readonly ConditionalWeakTable<Pawn, WorkRestrictions> Cache =
        new ConditionalWeakTable<Pawn, WorkRestrictions>();

    public static void InvalidatePawnCache(Pawn pawn) => Cache.Remove(pawn);

    /// <summary>Calculates work restrictions once per holder until vanilla invalidates work availability.</summary>
    public static WorkRestrictions WorkRestrictionsFor(Pawn pawn)
    {
        if (pawn.royalty == null || Scribe.mode != LoadSaveMode.Inactive || Faction.OfPlayerSilentFail == null) return null;
        if (Cache.TryGetValue(pawn, out WorkRestrictions cached)) return cached;
        if (pawn.GetPlayerTitle() is not { RestrictsWork: true } title) return null;

        List<WorkTypeDef> blocked = [];
        var allowedTags = WorkTags.None;
        var blockedTags = WorkTags.None;
        
        foreach (WorkTypeDef work in DefDatabase<WorkTypeDef>.AllDefsListForReading)
        {
            Passion passion = pawn.skills?.MaxPassionOfRelevantSkillsFor(work) ?? Passion.None;
            if (TitleCanBlock(title, work, passion))
            {
                blocked.Add(work);
                blockedTags |= work.workTags;
            }
            else allowedTags |= work.workTags;
        }

        // A shared tag must never disable an exempt job or turn a hunting restriction into pacifism.
        WorkTags tags = blockedTags & ~allowedTags & ~(WorkTags.Violent | WorkTags.Shooting);
        var result = new WorkRestrictions(blocked, tags);
        Cache.AddOrUpdate(pawn, result);
        return result;
    }

    // Major passion bypasses fixed restrictions. Treatment and rest always remain available. todo exclude modded work too
    private static bool TitleCanBlock(PlayerTitleDef title, WorkTypeDef work, Passion passion) =>
        work.defName is not ("Patient" or "PatientBedRest") && passion < Passion.Major &&
        (passion < title.minimumWorkPassion || (work.workTags & title.restrictedWork) != 0);
}
