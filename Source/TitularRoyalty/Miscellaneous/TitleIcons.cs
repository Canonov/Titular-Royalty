using UnityEngine;

namespace TitularRoyalty;

/// <summary>Built on first icon use after defs and textures have loaded.</summary>
internal static class TitleIcons
{
    internal static readonly List<TitleIconSetDef> Categories = [];
    internal static readonly Dictionary<string, Texture2D> Textures = [];

    static TitleIcons()
    {
        foreach (var set in DefDatabase<TitleIconSetDef>.AllDefs)
        {
            if (!set.LoadIcons()) continue;
            Categories.Add(set);
            foreach (var icon in set.icons)
                Textures.TryAdd(icon.texturePath, icon.texture);
        }

        // Existing preset XML (including VFE Empire) uses bare texture names.
        foreach (var texture in Textures.Values.ToArray())
            Textures.TryAdd(texture.name, texture);

        var extras = TitleIconSetDefOf.TR_Extras;
        if (extras == null || !Categories.Contains(extras)) return;
        var assigned = Textures.Values.ToHashSet();
        AddLoose("TRIcons");
        if (ModLister.HasActiveModWithName("Vanilla Factions Expanded - Empire"))
            AddLoose("UI/NobleRanks");

        void AddLoose(string folder)
        {
            foreach (var texture in ContentFinder<Texture2D>.GetAllInFolder(folder).OrderBy(t => t.name))
            {
                string path = $"{folder}/{texture.name}";
                if (!assigned.Add(texture) || !Textures.TryAdd(path, texture)) continue;
                Textures.TryAdd(texture.name, texture);
                extras.icons.Add(new TitleIconEntry { rank = texture.name, texturePath = path, texture = texture });
            }
        }
    }

    internal static TitleIconSetDef Resolve(TitleIconSetDef set) =>
        set is { pickerOnly: false } && Categories.Contains(set) ? set :
        Categories.Contains(TitleIconSetDefOf.TR_Realms) ? TitleIconSetDefOf.TR_Realms :
        Categories.FirstOrDefault(s => !s.pickerOnly);

    internal static TitleIconSetDef Active => Resolve(Find.PlayerTitles?.IconSet);

    internal static Texture2D Get(string path, string rank, TitleTiers tier, TitleIconSetDef set = null)
    {
        if (path != null && Textures.TryGetValue(path, out var fixedIcon)) return fixedIcon;
        set ??= Active;
        return set?.Lookup(rank)?.texture ?? set?.Default(tier)?.texture ?? Resources.CrownIcon;
    }
}
