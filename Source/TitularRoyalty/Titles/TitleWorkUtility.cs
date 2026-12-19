using System.Runtime.CompilerServices;

namespace TitularRoyalty.Titles;

/// <summary>Evaluates player-title restrictions independently of vanilla conceit and other incapabilities.</summary>
internal static class TitleWorkUtility
{
    internal sealed record Restrictions(List<WorkTypeDef> Types, WorkTags Tags);

    private static readonly ConditionalWeakTable<Pawn, Restrictions> Cache = new();

    internal static void Invalidate(Pawn pawn) => Cache.Remove(pawn);

    /// <summary>Calculates work restrictions once per holder until vanilla invalidates work availability.</summary>
    internal static Restrictions For(Pawn pawn)
    {
        if (pawn.royalty == null || Scribe.mode != LoadSaveMode.Inactive || Faction.OfPlayerSilentFail == null) return null;
        if (Cache.TryGetValue(pawn, out Restrictions cached)) return cached;
        if (pawn.PlayerTitle is not { RestrictsWork: true } title) return null;

        List<WorkTypeDef> blocked = [];
        WorkTags allowedTags = WorkTags.None;
        WorkTags blockedTags = WorkTags.None;
        foreach (WorkTypeDef work in DefDatabase<WorkTypeDef>.AllDefsListForReading)
        {
            Passion passion = pawn.skills?.MaxPassionOfRelevantSkillsFor(work) ?? Passion.None;
            if (Blocks(title, work, passion))
            {
                blocked.Add(work);
                blockedTags |= work.workTags;
            }
            else allowedTags |= work.workTags;
        }

        // A shared tag must never disable an exempt job or turn a hunting restriction into pacifism.
        WorkTags tags = blockedTags & ~allowedTags & ~(WorkTags.Violent | WorkTags.Shooting);
        var result = new Restrictions(blocked, tags);
        Cache.AddOrUpdate(pawn, result);
        return result;
    }

    /// <summary>Major passion bypasses fixed restrictions. Treatment and rest always remain available.</summary>
    internal static bool Blocks(PlayerTitleDef title, WorkTypeDef work, Passion passion) =>
        work.defName is not ("Patient" or "PatientBedRest") && passion < Passion.Major &&
        (passion < title.minimumWorkPassion || (work.workTags & title.restrictedWork) != 0);
}
