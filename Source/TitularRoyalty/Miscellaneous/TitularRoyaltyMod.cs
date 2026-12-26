using HarmonyLib;

namespace TitularRoyalty;

/// <summary>Initializes Titular Royalty and registers its Harmony integration.</summary>
[UsedImplicitly]
public class TitularRoyaltyMod : Mod
{
    public TitularRoyaltyMod(ModContentPack content) : base(content)
    {
        TRLog.Message($"Loading v{content.ModMetaData.ModVersion}");
        ApplyPatches();
    }

    /// <summary>Use the standalone title icon hooks only when VFE Empire is absent.</summary>
    private static void ApplyPatches()
    {
        var harmony = new Harmony("com.TitularRoyalty.patches");
        var assembly = typeof(TitularRoyaltyMod).Assembly;

        if (!ModsConfig.IsActive("oskarpotocki.vfe.empire"))
            harmony.PatchCategory(assembly, TRPatchCategories.VFENotEnabled);

        harmony.PatchAllUncategorized(assembly);
    }
}
