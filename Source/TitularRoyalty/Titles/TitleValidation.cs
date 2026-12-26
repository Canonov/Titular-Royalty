namespace TitularRoyalty.Titles;

/// <summary>Evaluates saved selections without altering the choices the player can repair.</summary>
public static class TitleValidation
{
    public readonly record struct Evaluation(List<TitleFeatureDef> Usable, int Downsides, int Balance,
        bool ConfigurationValid, int Minimum)
    {
        public bool Funded => ConfigurationValid && Downsides >= Minimum && Balance >= 0;
    }

    public static TitleTierDef ResolveTier(TitleTiers tier)
    {
        TitleTierDef match = null;
        foreach (TitleTierDef candidate in DefDatabase<TitleTierDef>.AllDefs)
        {
            if (candidate.tier != tier) continue;
            if (match != null || candidate.minimum < 0) return null;
            match = candidate;
        }
        return match;
    }

    public static bool UsableFeature(TitleFeatureDef feature) =>
        feature != null && !string.IsNullOrWhiteSpace(feature.label) && !feature.FeatureErrors().Any();

    public static Evaluation Evaluate(TitleDesign design)
    {
        TitleTierDef tier = design.Tier;
        List<TitleFeatureDef> choices = design.features;
        List<TitleFeatureDef> usable = [];
        
        if (choices == null) 
            return new Evaluation(usable, Downsides: 0, Balance: 0, ConfigurationValid: false, Minimum: tier?.minimum ?? 0);

        int earned = 0, balance = 0;
        outer: for (int i = 0; i < choices.Count; i++)
        {
            TitleFeatureDef feature = choices[i];
            if (!UsableFeature(feature)) 
                continue;
            
            // Compare against the original selection so both sides of every conflict are suspended.
            for (int j = 0; j < choices.Count; j++)
            {
                if (i != j && choices[j] != null && feature.ConflictsWith(choices[j]))
                {
                    continue outer;
                }
            }

            usable.Add(feature);
            earned += Math.Max(0, feature.points);
            balance += feature.points;
        }

        return new Evaluation(usable, Downsides: earned, Balance: balance,
            ConfigurationValid: tier != null && Enum.IsDefined(design.tier) && usable.Count == choices.Count,
            Minimum: tier?.minimum ?? 0);
    }

    internal static int QuarantineInvalidSlots(List<TitleDesign> roster, List<TitleDesign> quarantine)
    {
        HashSet<int> claimed = [];
        return roster.RemoveAll(design =>
        {
            if (design?.slot is >= 1 and <= TitlePool.Capacity &&
                Enum.IsDefined(design.tier) && !string.IsNullOrWhiteSpace(design.label) && claimed.Add(design.slot))
            {
                return false;
            }

            if (design != null) quarantine.Add(design);
            Log.Warning($"[Titular Royalty] Invalid or duplicate roster entry: slot {design?.slot}, label '{design?.label}', tier {design?.tier}.");
            return true;
        });
    }
}
