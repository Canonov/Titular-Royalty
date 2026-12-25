using HarmonyLib;
using UnityEngine;

namespace TitularRoyalty.Patches;

/// <summary>Integrates custom player icons with VFE Empire.</summary>
[HarmonyPatchCategory("VFEEmpire")]
[HarmonyPatch(typeof(Widgets), nameof(Widgets.DefIcon))]
public static class Patch_RoyalTitleIcons
{
    /// <summary>Draws the player title icon and leaves other defs to vanilla.</summary>
    private static bool Prefix(Rect rect, Def def, float scale = 1f)
    {
        if (def is not PlayerTitleDef titleDef)
            return true;

        Texture2D icon = Resources.GetTitleIcon(titleDef);

        if (icon != null)
        {
            Widgets.DrawTextureFitted(rect, icon, scale);
            return false;
        }

        Log.Message("Titular Royalty: Could not find icon for " + titleDef.defName + " in DefIcon_RoyalIconsPrefix.");
        return true;
    }
}
