using UnityEngine;

namespace TitularRoyalty;

/// <summary>Loads shared UI textures and resolves selectable title icons.</summary>
[StaticConstructorOnStartup, UsedImplicitly]
public class Resources
{
    public static readonly Texture2D CrownIcon = ContentFinder<Texture2D>.Get("UI/Gizmos/givetitleicon");
    public static readonly Texture2D TRWidget = ContentFinder<Texture2D>.Get("UI/TRwidget");
    public static readonly Texture2D TRCrownWidget = ContentFinder<Texture2D>.Get("UI/TRcrownwidget");

    internal static readonly Texture2D Crest = ContentFinder<Texture2D>.Get("UI/Icons/CrownIcon");
    private static readonly Dictionary<string, Texture2D> FeatureIcons = [];
    internal static readonly Texture2D FeatureFade = CreateFeatureFade();

    private static Dictionary<string, Texture2D> customIcons;
    public static Dictionary<string, Texture2D> CustomIcons
    {
        get
        {
            if (customIcons.NullOrEmpty())
            {
                customIcons = ContentFinder<Texture2D>.GetAllInFolder("TRIcons").ToDictionary(x => x.name, x => x);

                if (ModLister.HasActiveModWithName("Vanilla Factions Expanded - Empire"))
                {
                    foreach (var icon in ContentFinder<Texture2D>.GetAllInFolder("UI/NobleRanks"))
                    {
                        customIcons.Add(icon.name, icon);
                    }
                }
            }

            return customIcons;
        }
    }

    /// <summary>Resolves the chosen icon or tier default, falling back to the crown.</summary>
    public static Texture2D GetTitleIcon(PlayerTitleDef title) =>
        CustomIcons.GetValueOrDefault(title.iconName ?? $"RankIcon{(int)title.titleTier}", CrownIcon);

    /// <summary>Cache feature icons on first draw, using the crown for missing artwork.</summary>
    internal static Texture2D GetFeatureIcon(TitleFeatureDef feature)
    {
        if (string.IsNullOrEmpty(feature.iconPath))
            return CrownIcon;
        if (!FeatureIcons.TryGetValue(feature.iconPath, out Texture2D icon))
            FeatureIcons[feature.iconPath] = icon = ContentFinder<Texture2D>.Get(feature.iconPath, false) ?? CrownIcon;
        return icon;
    }

    private static Texture2D CreateFeatureFade()
    {
        var texture = new Texture2D(1, 32) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 32; y++)
            texture.SetPixel(0, y, new Color(0, 0, 0, .34f * (1 - y / 31f)));
        texture.Apply();
        return texture;
    }
}
