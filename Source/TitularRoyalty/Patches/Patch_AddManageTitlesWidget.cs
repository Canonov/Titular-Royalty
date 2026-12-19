using TitularRoyalty.UI.Windows;
using HarmonyLib;
using TitularRoyalty.Localisation;

namespace TitularRoyalty.Patches;

/// <summary>Adds the map controls shortcut to title management.</summary>
[HarmonyPatch]
public class Patch_AddManageTitlesWidget
{
    /// <summary>Opens the roster from the map view only.</summary>
    [HarmonyPatch(typeof(PlaySettings), nameof(PlaySettings.DoPlaySettingsGlobalControls))]
    [HarmonyPostfix]
    private static void PlaySettings_DoPlaySettingsGlobalControls_Postfix(WidgetRow row, bool worldView)
    {
        if (!worldView && row.ButtonIcon(Resources.TRWidget, CommandKeys.MapTooltip.Translate()))
        {
            Find.WindowStack.Add(new Dialog_ManageTitles());
        }
    }
}
