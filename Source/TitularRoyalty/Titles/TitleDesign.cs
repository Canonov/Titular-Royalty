namespace TitularRoyalty.Titles;

/// <summary>Stores a title template, editable draft or saved design. Slot zero identifies a new draft.</summary>
public sealed class TitleDesign : IExposable
{
    public int slot;
    public string label = "", labelFemale = "", description = "", iconName;
    public TitleTiers tier;
    public List<TitleFeatureDef> features = [];

    /// <summary>Resolves this saved design's assigned runtime slot.</summary>
    public PlayerTitleDef Title => TitlePool.Get(slot);
    public TitleTierDef Tier => DefDatabase<TitleTierDef>.AllDefs.Single(t => t.tier == tier);
    public int Downside => features.Sum(f => Math.Max(0, f.points));
    public int Balance => features.Sum(f => f.points);

    /// <summary>Checks the name, feature bindings, exclusions, tier minimum and available points.</summary>
    public bool Valid
    {
        get
        {
            if (string.IsNullOrWhiteSpace(label) || features == null || !Enum.IsDefined(tier)) return false;
            for (int i = 0; i < features.Count; i++)
            {
                var feature = features[i];
                if (feature == null || feature.FeatureErrors().Any()) return false;
                for (int j = 0; j < i; j++)
                    if (feature.ConflictsWith(features[j])) return false;
            }
            return Downside >= Tier.minimum && Balance >= 0;
        }
    }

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
        Scribe_Values.Look(ref iconName, "iconName");
        Scribe_Values.Look(ref tier, "tier");
        if (Scribe.mode == LoadSaveMode.LoadingVars && Scribe.loader.curXmlParent["features"] is { } savedFeatures)
            UpgradeFeatureNames(savedFeatures);
        Scribe_Collections.Look(ref features, "features", LookMode.Def);
        features ??= [];
        features.RemoveAll(f => f == null);
    }

    /// <summary>Maps the original short names before Scribe resolves feature references.</summary>
    private static void UpgradeFeatureNames(System.Xml.XmlNode savedFeatures)
    {
        foreach (System.Xml.XmlNode item in savedFeatures.ChildNodes)
        {
            var replacement = item.InnerText switch
            {
                "TR_Normal" => "TR_Feature_Clothing_Normal",
                "TR_Good" => "TR_Feature_Clothing_Good",
                "TR_Excellent" => "TR_Feature_Clothing_Excellent",
                "TR_Moderate" => "TR_Feature_Expectations_Moderate",
                "TR_High" => "TR_Feature_Expectations_High",
                "TR_Noble" => "TR_Feature_Expectations_Noble",
                "TR_Royal" => "TR_Feature_Expectations_Royal",
                "TR_SkyHigh" => "TR_Feature_Expectations_SkyHigh",
                "TR_Dignifiedmeditation" => "TR_Feature_Privileges_DignifiedMeditation",
                "TR_Inheritable" => "TR_Feature_Succession_Inheritable",
                _ => null
            };
            if (replacement != null) item.InnerText = replacement;
        }
    }
}
