using HarmonyLib;

namespace TitularRoyalty;

/// <summary>Initializes Titular Royalty and registers its Harmony integration.</summary>
[UsedImplicitly]
public class TitularRoyaltyMod : Mod
{
    public TitularRoyaltyMod(ModContentPack content) : base(content)
    {
        Log.Message($"Loading Titular Royalty v-{content.ModMetaData.ModVersion}");
        ApplyPatches();
    }

    /// <summary>Loads general patches and enables the icon patch when VFE Empire is active.</summary>
    private static void ApplyPatches()
    {
        var harmony = new Harmony("com.TitularRoyalty.patches");
        var assembly = typeof(TitularRoyaltyMod).Assembly;

        // Add icons to the Royal Titles
        if (ModLister.HasActiveModWithName("Vanilla Factions Expanded - Empire"))
            harmony.PatchCategory(assembly, "VFEEmpire");

        // Apply Patches
        harmony.PatchAllUncategorized(assembly);
    }
}
