using UnityEngine;

namespace TitularRoyalty.UI.Styling;

/// <summary>Loads the preview artwork on first use and reuses textures across repaints.</summary>
internal static class TitleArt
{
    public static readonly Texture2D Crest = ContentFinder<Texture2D>.Get("UI/Icons/CrownIcon");
    public static readonly Texture2D Staff = ContentFinder<Texture2D>.Get("Things/Item/Equipment/RoyalScepter");
    private static readonly Dictionary<string, Texture2D> icons = [];

    public static Texture2D Feature(TitleFeatureDef feature)
    {
        if (string.IsNullOrEmpty(feature.iconPath))
            return Resources.CrownIcon;
        if (!icons.TryGetValue(feature.iconPath, out var icon))
            icons[feature.iconPath] = icon = ContentFinder<Texture2D>.Get(feature.iconPath, false) ?? Resources.CrownIcon;
        return icon;
    }
}
