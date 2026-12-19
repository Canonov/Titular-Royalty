#nullable enable
using TitularRoyalty.Titles.Effects;

namespace TitularRoyalty.Titles.Defs;

/// <summary>Groups effects into one selectable feature with a single point value.</summary>
public sealed class TitleFeatureDef : Def
{
    public TitleFeatureCategoryDef category = null!;
    public string? iconPath;
    public int points;
    public List<TitleFeatureDef> incompatibleWith = [];
    public List<string> exclusionTags = [];
    public List<TitleFeatureEffect> effects = [];

    /// <summary>Applies the configured effects in XML order to the current runtime slot.</summary>
    public void Apply(PlayerTitleDef title)
    {
        foreach (var effect in effects) effect.Apply(title);
    }

    /// <summary>Returns true for duplicates, shared exclusion tags or an explicit conflict in either direction.</summary>
    public bool ConflictsWith(TitleFeatureDef other) =>
        this == other || incompatibleWith.Contains(other) || other.incompatibleWith.Contains(this) ||
        exclusionTags.Any(other.exclusionTags.Contains);

    /// <summary>Validates the same feature configuration for XML, presets and editor drafts.</summary>
    internal IEnumerable<string> FeatureErrors()
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (category == null) yield return "Missing title feature category.";
        var seen = new HashSet<TitleFeatureDef>();
        foreach (TitleFeatureDef feature in incompatibleWith)
        {
            if (feature == null) yield return "Missing incompatible feature.";
            else if (feature == this) yield return "A feature cannot be incompatible with itself.";
            else if (!seen.Add(feature)) yield return $"Duplicate incompatible feature {feature.defName}.";
        }

        if (effects.NullOrEmpty())
        {
            yield return "A title feature requires at least one effect.";
            yield break;
        }

        for (int i = 0; i < effects.Count; i++)
        {
            if (effects[i] is not { } effect)
            {
                yield return $"Missing title effect at position {i + 1}.";
                continue;
            }

            foreach (var error in effect.ConfigErrors(this))
                yield return $"Effect {i + 1}: {error}";
        }
    }

    /// <summary>Reports the feature's own errors and those of its nested effects.</summary>
    public override IEnumerable<string> ConfigErrors() => base.ConfigErrors().Concat(FeatureErrors());
}
