using UnityEngine;

namespace TitularRoyalty;

/// <summary>Loads shared UI textures and resolves selectable title icons.</summary>
[StaticConstructorOnStartup, UsedImplicitly]
public class Resources
{
    public static readonly Texture2D CrownIcon = ContentFinder<Texture2D>.Get("UI/Gizmos/givetitleicon");
    public static readonly Texture2D TRWidget = ContentFinder<Texture2D>.Get("UI/TRwidget");
    public static readonly Texture2D TRCrownWidget = ContentFinder<Texture2D>.Get("UI/TRcrownwidget");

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
}
