namespace TitularRoyalty.Titles.Effects;

/// <summary>Allows the holder to use dignified meditation foci.</summary>
public sealed class TitleFeatureEffect_Meditation : TitleFeatureEffect
{
    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.allowDignifiedMeditationFocus = true;
}
