namespace TitularRoyalty.Titles.Effects;

/// <summary>Sets the lowest acceptable quality of the holder's apparel.</summary>
public sealed class TitleFeatureEffect_Clothing : TitleFeatureEffect
{
    // Awful is a valid quality, so reserve an undefined value for missing XML.
    [UsedImplicitly(ImplicitUseKindFlags.Assign)]
    public QualityCategory quality = (QualityCategory)255;

    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.requiredMinimumApparelQuality = quality;

    /// <inheritdoc/>
    public override IEnumerable<string> ConfigErrors(TitleFeatureDef parent)
    {
        if (!Enum.IsDefined(quality)) yield return "Missing or invalid apparel quality.";
        foreach (var error in RequirementErrors(parent, "TR_ApparelQuality")) yield return error;
    }
}
