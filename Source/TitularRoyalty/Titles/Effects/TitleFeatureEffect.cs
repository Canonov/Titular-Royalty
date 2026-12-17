namespace TitularRoyalty.Titles.Effects;

/// <summary>Shared XML configuration and behaviour for one effect of a selectable feature.</summary>
public abstract class TitleFeatureEffect
{
    /// <summary>Writes the effect to the supplied title without changing this shared configuration.</summary>
    public abstract void Apply(PlayerTitleDef title);

    /// <summary>Reports invalid effect data and constraints on its parent feature.</summary>
    public virtual IEnumerable<string> ConfigErrors(TitleFeatureDef parent) => [];

    /// <summary>Requires a shared exclusion tag across features and a single requirement within each feature.</summary>
    protected IEnumerable<string> RequirementErrors(TitleFeatureDef parent, string exclusionTag)
    {
        if (!parent.exclusionTags.Contains(exclusionTag))
            yield return $"{GetType().Name} requires the exclusion tag {exclusionTag}.";
        if (parent.effects.Count(effect => effect?.GetType() == GetType()) > 1)
            yield return $"Duplicate {GetType().Name} requirement.";
    }
}
