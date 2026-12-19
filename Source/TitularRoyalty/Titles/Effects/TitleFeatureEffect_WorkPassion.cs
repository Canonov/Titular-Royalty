namespace TitularRoyalty.Titles.Effects;

/// <summary>Requires passion in at least one relevant skill for ordinary work.</summary>
public sealed class TitleFeatureEffect_WorkPassion : TitleFeatureEffect
{
    public Passion minimum;

    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.minimumWorkPassion = minimum;

    /// <inheritdoc/>
    public override IEnumerable<string> ConfigErrors(TitleFeatureDef parent)
    {
        if (minimum is not (Passion.Minor or Passion.Major)) yield return "Invalid minimum passion.";
        foreach (string error in RequirementErrors(parent, "TR_WorkPassion")) yield return error;
    }
}
