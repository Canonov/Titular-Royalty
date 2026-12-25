namespace TitularRoyalty.Titles.Defs;

/// <summary>A reusable royal title referenced by vanilla pawn royalty trackers.</summary>
public sealed class PlayerTitleDef : RoyalTitleDef
{
    public string iconName;
    public TitleTiers titleTier;
    public WorkTags restrictedWork;
    public Passion minimumWorkPassion;
    public bool RestrictsWork => restrictedWork != WorkTags.None || minimumWorkPassion != Passion.None;

    /// <summary>Clears design state while keeping the generated def identity intact.</summary>
    public void Reset()
    {
        label = defName;
        labelFemale = description = iconName = null;
        titleTier = default;
        seniority = favorCost = 0;
        tags = [];
        awardThought = lostThought = null;
        minExpectation = null;
        restrictedWork = WorkTags.None;
        minimumWorkPassion = Passion.None;
        requiredMinimumApparelQuality = QualityCategory.Awful;
        canBeInherited = allowDignifiedMeditationFocus = false;
        ClearCachedData();
    }

    /// <summary>Replaces this slot's metadata and effects with the current design and rank.</summary>
    public void ApplyDesign(TitleDesign design, int seniority)
    {
        Reset();
        label = design.label;
        labelFemale = string.IsNullOrWhiteSpace(design.labelFemale) ? null : design.labelFemale;
        description = design.description;
        iconName = design.iconName;
        titleTier = design.tier;
        this.seniority = seniority;
        tags = ["PlayerTitle"];
        favorCost = 100;
        awardThought = DefDatabase<ThoughtDef>.GetNamed("GainedTitle");
        lostThought = DefDatabase<ThoughtDef>.GetNamed("LostTitle");

        bool allowPerks = design.Downsides >= design.Tier.minimum && design.PointBalance >= 0;
        foreach (var feature in design.features)
            if (feature.points >= 0 || allowPerks)
                feature.Apply(this);
        ClearCachedData();
    }
}
