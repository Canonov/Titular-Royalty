using UnityEngine;

namespace TitularRoyalty.Titles.Defs;

[DefOf]
public static class TitleIconSetDefOf
{
    public static TitleIconSetDef TR_Realms;
    public static TitleIconSetDef TR_Extras;

    static TitleIconSetDefOf() => DefOfHelper.EnsureInitializedInCtor(typeof(TitleIconSetDefOf));
}

public sealed class TitleIconEntry
{
    public string rank, label, texturePath;
    [Unsaved] internal Texture2D texture;
    internal string Label => label != null && label.CanTranslate() ? label.Translate().ToString() : label ?? rank;
}

public sealed class TitleIconDefaults
{
    public string Lowborn, Gentry, LowNoble, HighNoble, Royalty, Sovereign;

    internal string Rank(TitleTiers tier) => tier switch
    {
        TitleTiers.Lowborn => Lowborn,
        TitleTiers.Gentry => Gentry,
        TitleTiers.LowNoble => LowNoble,
        TitleTiers.HighNoble => HighNoble,
        TitleTiers.Royalty => Royalty,
        TitleTiers.Sovereign => Sovereign,
        _ => null
    };
}

public sealed class TitleIconSetDef : Def
{
    public bool pickerOnly;
    public TitleIconDefaults tierDefaults;
    public List<TitleIconEntry> icons = [];
    private readonly Dictionary<string, TitleIconEntry> ranks = [];

    internal TitleIconEntry Lookup(string rank) => rank == null ? null : ranks.GetValueOrDefault(rank);
    internal TitleIconEntry Default(TitleTiers tier) => Lookup(tierDefaults?.Rank(tier));

    internal bool LoadIcons()
    {
        ranks.Clear();
        foreach (var entry in icons)
        {
            if (string.IsNullOrWhiteSpace(entry?.rank) || !ranks.TryAdd(entry.rank, entry))
                return Invalid($"missing or duplicate rank '{entry?.rank}'");
            if (string.IsNullOrWhiteSpace(entry.texturePath) ||
                (entry.texture = ContentFinder<Texture2D>.Get(entry.texturePath, false)) == null)
                return Invalid($"missing texture '{entry.texturePath}' for {entry.rank}");
        }
        if (!pickerOnly)
            foreach (var tier in Enum.GetValues<TitleTiers>())
                if (Default(tier) == null)
                    return Invalid($"missing or unknown default for {tier}");
        return true;

        bool Invalid(string reason)
        {
            Log.Error($"[Titular Royalty] Ignoring icon set {defName}: {reason}.");
            return false;
        }
    }
}
