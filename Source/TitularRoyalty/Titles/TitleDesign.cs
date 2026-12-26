namespace TitularRoyalty.Titles;

/// <summary>Stores a title template, editable draft or saved design. Slot zero identifies a new draft.</summary>
public sealed class TitleDesign : IExposable
{
    public int slot;
    public string label = "", labelFemale = "", description = "", iconName;
    public string iconRank;
    public bool followTier;
    public string AutomaticRank => followTier ? null : iconRank;
    public TitleTiers tier;
    public List<TitleFeatureDef> features = [];

    /// <summary>Resolves this saved design's assigned runtime slot.</summary>
    public PlayerTitleDef Title => TitlePool.GetDefFromSlot(slot);
    
    public TitleTierDef Tier => TitleValidation.ResolveTier(tier);
    public string TierLabel => Tier?.LabelCap.ToString() ?? tier.ToString();

    public int Downsides => TitleValidation.Evaluate(this).Downsides;
    public int PointBalance => TitleValidation.Evaluate(this).Balance;
    public bool Valid => !string.IsNullOrWhiteSpace(label) && TitleValidation.Evaluate(this).Funded;

    /// <summary>Removes a selected feature or replaces conflicting selections before adding it.</summary>
    public void ToggleFeature(TitleFeatureDef feature)
    {
        if (features.Remove(feature)) return;
        features.RemoveAll(feature.ConflictsWith);
        features.Add(feature);
    }

    /// <summary>Copies editable state while sharing immutable feature definitions.</summary>
    public TitleDesign Copy()
    {
        var copy = (TitleDesign)MemberwiseClone();
        copy.features = [.. features];
        return copy;
    }

    /// <summary>Stores selected features by def name and discards missing references on load.</summary>
    public void ExposeData()
    {
        Scribe_Values.Look(ref slot, "slot");
        Scribe_Values.Look(ref label, "label", "");
        Scribe_Values.Look(ref labelFemale, "labelFemale", "");
        Scribe_Values.Look(ref description, "description", "");
        Scribe_Values.Look(ref iconRank, "iconRank");
        Scribe_Values.Look(ref followTier, "followTier");
        Scribe_Values.Look(ref iconName, "iconName");
        Scribe_Values.Look(ref tier, "tier");
        Scribe_Collections.Look(ref features, "features", LookMode.Def);
        features ??= [];
        if (Scribe.mode == LoadSaveMode.LoadingVars && features.RemoveAll(feature => feature == null) > 0)
            TRLog.Warning($"Removed unresolved features from '{label}' (slot {slot}).");
    }
}
