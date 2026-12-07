using UnityEngine;
using HarmonyLib;

namespace TitularRoyalty;

[UsedImplicitly]
public class TRSettings : ModSettings
{
    internal static bool inheritanceEnabled = true;
    internal static bool clothingQualityRequirements = true;
    internal static bool titleHolderMoodBonus = true;
    internal static bool familyTitleMoodBonus = true;

    public override void ExposeData()
    {
        Scribe_Values.Look(ref inheritanceEnabled, "inheritanceEnabled", true);
        Scribe_Values.Look(ref clothingQualityRequirements, "clothingQualityRequirements", true);
        Scribe_Values.Look(ref titleHolderMoodBonus, "titleHolderMoodBonus", true);
        Scribe_Values.Look(ref familyTitleMoodBonus, "familyTitleMoodBonus", true);
        base.ExposeData();
    }
}

[UsedImplicitly]
public class TitularRoyaltyMod : Mod
{
    public TitularRoyaltyMod(ModContentPack content) : base(content)
    {
        Log.Message($"Loading Titular Royalty v-{content.ModMetaData.ModVersion}");
        GetSettings<TRSettings>(); //Required to bind this mod class with the settings class.
        ApplyPatches();
    }
    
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

    //Name that shows at the top
    public override string SettingsCategory() => "TR_modname".Translate();

    //Main Rendering
    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listingStandard = new Listing_Standard();
        listingStandard.Begin(inRect);
        
        //Miscellanous Toggles
        listingStandard.Gap();

        Rect miscOptions = listingStandard.GetRect(32);
        Text.Font = GameFont.Medium;
        Text.Anchor = TextAnchor.MiddleCenter;
        Widgets.Label(miscOptions, "TR_miscoptionstitle".Translate());
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.UpperLeft;
        listingStandard.Gap();

        //First row of checkbox options
        listingStandard.CheckboxLabeled("TR_checkbox_vanillainheritance".Translate(), ref TRSettings.inheritanceEnabled);
        listingStandard.CheckboxLabeled("TR_checkbox_needsclothesquality".Translate(), ref TRSettings.clothingQualityRequirements);
        listingStandard.CheckboxLabeled("TR_checkbox_titleholdermoodbonus".Translate(), ref TRSettings.titleHolderMoodBonus);
        listingStandard.CheckboxLabeled("TR_checkbox_familytitlemoodbonus".Translate(), ref TRSettings.familyTitleMoodBonus);
            
        listingStandard.End();
        base.DoSettingsWindowContents(inRect);
    }

    // END SETTINGS
    //===================================

}
