using System.Reflection;
using HarmonyLib;
using UnityEngine;
// ReSharper disable InconsistentNaming

namespace TitularRoyalty.Patches;

/// <summary>The Bio title drawer uses a faction texture directly, bypassing Widgets.DefIcon.</summary>
[HarmonyPatch]
public static class Patch_BioTitleIcon
{
    private static MethodBase TargetMethod()
    {
        // Locate the captured title by name instead of depending on compiler-generated lambda numbers.
        return typeof(CharacterCardUtility).GetNestedTypes(AccessTools.all)
            .Where(type => type.GetField("localTitle", AccessTools.all)?.FieldType == typeof(RoyalTitle))
            .SelectMany(AccessTools.GetDeclaredMethods)
            .Single(m => m.ReturnType == typeof(void) && m.GetParameters() is [{ ParameterType: var type }]
                && type == typeof(Rect));
    }

    // The first texture is the row background, the second is the faction emblem.
    [HarmonyInfix(typeof(GUI), nameof(GUI.DrawTexture), typeof(Rect), typeof(Texture), Positions = [2])]
    [HarmonyPrefix]
    private static bool DrawIcon(Rect position, [HarmonyOuter] RoyalTitle ___localTitle)
    {
        if (___localTitle.def is not PlayerTitleDef player) return true;

        Patch_RoyalTitleIcons.DrawTitleIcon(position, player, 1f, 1f, glow: true);
        return false;
    }
}
