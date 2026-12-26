namespace TitularRoyalty.Titles.Defs;

/// <summary>A reusable royal title referenced by vanilla pawn royalty trackers.</summary>
public sealed class PlayerTitleDef : RoyalTitleDef
{
    public string iconName, iconRank;
    public TitleTiers titleTier;
    public WorkTags restrictedWork;
    public Passion minimumWorkPassion;
    public bool RestrictsWork => restrictedWork != WorkTags.None || minimumWorkPassion != Passion.None;

    /// <summary>Clears design state</summary>
    public void Reset()
    {
        label = defName;
        labelFemale = description = iconName = iconRank = null;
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

    /// <summary>Replaces this slot's data and effects with the current design and rank</summary>
    public void ApplyDesign(TitleDesign design, int newSeniority)
    {
        Reset();
        label = design.label;
        labelFemale = string.IsNullOrWhiteSpace(design.labelFemale) ? null : design.labelFemale;
        description = design.description;
        iconName = design.iconName;
        iconRank = design.AutomaticRank;
        titleTier = design.tier;
        seniority = newSeniority;
        tags = ["PlayerTitle"];
        favorCost = 100;
        awardThought = DefDatabase<ThoughtDef>.GetNamed("GainedTitle");
        lostThought = DefDatabase<ThoughtDef>.GetNamed("LostTitle");

        var evaluation = TitleValidation.Evaluate(design);
        foreach (TitleFeatureDef feature in evaluation.Usable.Where(feature => feature.points >= 0 || evaluation.Funded))
            feature.Apply(this);
        
        ClearCachedData();
    }
}
