namespace TitularRoyalty.Titles.Effects;

/// <summary>Combines work tags that require major passion for this title.</summary>
public sealed class TitleFeatureEffect_WorkRestriction : TitleFeatureEffect
{
    public WorkTags tags;

    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.restrictedWork |= tags;

    /// <inheritdoc/>
    public override IEnumerable<string> ConfigErrors(TitleFeatureDef parent)
    {
        if (tags == WorkTags.None || (tags & ~KnownTags) != 0)
            yield return "Missing or invalid work tags.";
    }

    private static readonly WorkTags KnownTags = Enum.GetValues<WorkTags>().Aggregate((a, b) => a | b);
}
