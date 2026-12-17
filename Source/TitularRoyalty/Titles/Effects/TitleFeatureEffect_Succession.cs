namespace TitularRoyalty.Titles.Effects;

/// <summary>Allows a title to pass to an heir.</summary>
public sealed class TitleFeatureEffect_Succession : TitleFeatureEffect
{
    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.canBeInherited = true;
}
