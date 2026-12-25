namespace TitularRoyalty.Titles.Effects;

/// <summary>Sets the holder's minimum expectation level.</summary>
public sealed class TitleFeatureEffect_Expectations : TitleFeatureEffect
{
    [UsedImplicitly(ImplicitUseKindFlags.Assign)] 
    public ExpectationDef expectation;

    /// <inheritdoc/>
    public override void Apply(PlayerTitleDef title) => title.minExpectation = expectation;

    /// <inheritdoc/>
    public override IEnumerable<string> ConfigErrors(TitleFeatureDef parent)
    {
        if (expectation == null) yield return "Missing or invalid minimum expectation.";
        foreach (var error in RequirementErrors(parent, "TR_ExpectationLevel")) yield return error;
    }
}
