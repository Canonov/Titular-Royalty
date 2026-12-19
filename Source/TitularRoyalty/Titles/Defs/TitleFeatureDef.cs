#nullable enable
using TitularRoyalty.Titles.Effects;

namespace TitularRoyalty.Titles.Defs;

/// <summary>Groups effects into one selectable feature with a single point value.</summary>
public sealed class TitleFeatureDef : Def
{
    public TitleFeatureCategoryDef category = null!;
    public string? iconPath;
    public int points;
    public List<string> exclusionTags = [];
    public List<TitleFeatureEffect> effects = [];

    /// <summary>Applies the configured effects in XML order to the current runtime slot.</summary>
    public void Apply(PlayerTitleDef title)
    {
        foreach (var effect in effects) effect.Apply(title);
    }

    /// <summary>Returns true for a duplicate selection or any shared exclusion tag.</summary>
    public bool ConflictsWith(TitleFeatureDef other) =>
        this == other || exclusionTags.Any(other.exclusionTags.Contains);

    /// <summary>Validates the same feature configuration for XML, presets and editor drafts.</summary>
    internal IEnumerable<string> FeatureErrors()
    {
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (category == null) yield return "Missing title feature category.";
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
