using HarmonyLib;
using UnityEngine;
// ReSharper disable InconsistentNaming

namespace TitularRoyalty.Patches;

/// <summary>Draws player titles wherever the game requests a def icon.</summary>
[HarmonyPatch(typeof(Widgets), nameof(Widgets.DefIcon))]
public static class Patch_RoyalTitleIcons
{
    private static bool Prefix(Rect rect, Def def, float scale, float alpha)
    {
        if (def is not PlayerTitleDef title) 
            return true;
        
        DrawTitleIcon(rect, title, scale, alpha, glow: true);
        return false;
    }

    public static void DrawTitleIcon(Rect rect, PlayerTitleDef title, float scale, float alpha, bool glow)
    {
        if (Event.current.type != EventType.Repaint) 
            return;

        Color previous = GUI.color;
        try
        {
            if (glow && Faction.OfPlayer is { } player)
            {
                GUI.color = player.Color;
                Widgets.DrawTextureFitted(rect, Resources.TitleGlow, scale * 1.15f, alpha * previous.a * .65f);
            }

            GUI.color = Color.white;
            Widgets.DrawTextureFitted(rect, Resources.GetTitleIcon(title), scale, alpha * previous.a);
        }
        finally
        {
            GUI.color = previous;
        }
    }
}

/// <summary>Only the details header omits the glow. Leave links inside the card alone.</summary>
[HarmonyPatch(typeof(Dialog_InfoCard), nameof(Dialog_InfoCard.DoWindowContents))]
public static class Patch_TitleCardHeader
{
    [HarmonyInfix(typeof(Widgets), nameof(Widgets.DefIcon))]
    [HarmonyPrefix]
    private static bool DrawHeader(Rect rect, Def def, float scale, float alpha, [HarmonyOuter] RoyalTitleDef ___titleDef)
    {
        if ((def ?? ___titleDef) is not PlayerTitleDef player) 
            return true;

        Patch_RoyalTitleIcons.DrawTitleIcon(rect, player, scale, alpha, glow: false);
        return false;
    }
}

/// <summary>VFE Empire already supplies the missing title def for hyperlinks.</summary>
[HarmonyPatchCategory(TitularRoyaltyMod.PatchCategories.VFENotEnabled)]
[HarmonyPatch(typeof(Widgets), nameof(Widgets.HyperlinkWithIcon))]
public static class Patch_TitleIconSources
{
    [HarmonyInfix(typeof(Widgets), nameof(Widgets.DefIcon))]
    [HarmonyPrefix]
    private static void DefIcon_Postfix(ref Def def, [HarmonyOuter] Dialog_InfoCard.Hyperlink hyperlink)
    {
        // Supply the title def as the source
        def ??= hyperlink.titleDef as PlayerTitleDef;
    }
}
