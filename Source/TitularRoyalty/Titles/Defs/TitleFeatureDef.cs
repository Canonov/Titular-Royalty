#nullable enable
using TitularRoyalty.Titles.Effects;

namespace TitularRoyalty.Titles.Defs;

/// <summary>Groups effects into one selectable feature with a single point value.</summary>
[UsedImplicitly(ImplicitUseKindFlags.Assign, ImplicitUseTargetFlags.WithMembers)]
public class TitleFeatureDef : Def
{
    // XML loading can leave missing definitions and unresolved list entries null.
    public TitleFeatureCategoryDef? category;
    public string? iconPath;
    public int points;
    public List<TitleFeatureDef?>? incompatibleWith = [];
    public List<string>? exclusionTags = [];
    public List<TitleFeatureEffect?>? effects = [];

    /// <summary>Applies the configured effects in XML order to the current runtime slot.</summary>
    public void Apply(PlayerTitleDef title)
    {
        if (effects == null) return;
        foreach (TitleFeatureEffect? effect in effects)
            effect?.Apply(title);
    }

    /// <summary>Returns true for duplicates, shared exclusion tags or an explicit conflict in either direction.</summary>
    public bool ConflictsWith(TitleFeatureDef other) =>
        this == other || incompatibleWith?.Contains(other) == true || other.incompatibleWith?.Contains(this) == true ||
        (other.exclusionTags != null && exclusionTags?.Any(other.exclusionTags.Contains) == true);

    /// <summary>Validates the same feature configuration for XML, presets and editor drafts.</summary>
    internal IEnumerable<string> FeatureErrors()
    {
        if (category == null) yield return "Missing title feature category.";
        if (incompatibleWith == null || exclusionTags == null)
        {
            yield return "Missing title feature conflict lists.";
            yield break;
        }
        var seen = new HashSet<TitleFeatureDef>();
        foreach (TitleFeatureDef? feature in incompatibleWith)
        {
            if (feature == null) yield return "Missing incompatible feature.";
            else if (feature == this) yield return "A feature cannot be incompatible with itself.";
            else if (!seen.Add(feature)) yield return $"Duplicate incompatible feature {feature.defName}.";
        }

        if (effects is null or { Count: 0 })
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
