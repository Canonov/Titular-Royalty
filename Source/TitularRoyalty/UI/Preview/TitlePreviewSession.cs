namespace TitularRoyalty.UI.Preview;

/// <summary>Simulated holder. Its assignment refers only to a design owned by the preview.</summary>
internal sealed class PreviewPawn(string name, bool female = false, bool away = false)
{
    public string Name => name;
    public bool Away => away;
    public string Location => away ? "Caravan" : "Greyhaven";
    public TitleDesign Held { get; set; }

    public string DisplayName(TitleDesign title) =>
        female && !string.IsNullOrWhiteSpace(title.labelFemale) ? title.labelFemale : title.label;
}

/// <summary>Detached, highest-first roster shared by one run of the visual preview.</summary>
internal sealed class TitlePreviewSession
{
    public List<TitleDesign> Roster { get; } = [];
    private readonly Dictionary<int, PreviewPawn> colonists = [];
    public IEnumerable<PreviewPawn> People => examples.Concat(colonists.Values);
    private readonly PreviewPawn[] examples =
    [
        new("Arthur"), new("Ren"), new("Ada", true), new("Mira", true), new("Sol", away: true),
        new("Toma"), new("Lark", true), new("Iris", true), new("Theo"), new("Kit")
    ];

    public bool Full => Roster.Count >= TitlePool.Capacity;
    public string Message { get; set; }
    public TitleDesign Reveal { get; set; }

    public TitlePreviewSession()
    {
        Replace(DefDatabase<RealmTypeDef>.GetNamed("RealmType_Kingdom"));
        string[] ranks = ["King", "Duke", "Duke", "Baron", "Baron", "Baron", "Esquire"];
        for (int i = 0; i < ranks.Length; i++)
            examples[i].Held = Roster.FirstOrDefault(t => t.label == ranks[i]);
        Message = null;
    }

    public IEnumerable<PreviewPawn> Holders(TitleDesign title) => People.Where(p => p.Held == title);

    /// <summary>Copies the preset only after all assignments and entries have been checked.</summary>
    public bool Replace(RealmTypeDef preset)
    {
        if (People.Any(p => p.Held != null) || preset.titles == null ||
            preset.titles.Count > TitlePool.Capacity || preset.titles.Any(t => t?.Valid != true))
            return false;

        List<TitleDesign> incoming = preset.titles.OrderBy(t => t.tier).Reverse().Select(t => t.Copy()).ToList();
        Roster.Clear();
        Roster.AddRange(incoming);
        Reveal = Roster.FirstOrDefault();
        Message = $"Loaded {preset.LabelCap} into the preview.";
        return true;
    }

    /// <summary>Preserves holders on edit and puts new or retiered designs first in their tier.</summary>
    public bool Save(TitleDesign original, TitleDesign draft)
    {
        if (!draft.Valid || (original == null ? Full : !Roster.Contains(original)))
            return false;
        if (original != null && original.tier == draft.tier)
            Roster[Roster.IndexOf(original)] = draft;
        else
        {
            if (original != null)
                Roster.Remove(original);
            int index = Roster.FindIndex(t => t.tier <= draft.tier);
            Roster.Insert(index < 0 ? Roster.Count : index, draft);
        }

        if (original != null)
            foreach (PreviewPawn person in Holders(original)) person.Held = draft;
        Reveal = draft;
        Message = $"Saved {draft.label} in the preview.";
        return true;
    }

    public void Move(int from, int to)
    {
        if (from == to || from < 0 || from >= Roster.Count || to < 0 || to >= Roster.Count ||
            Roster[from].tier != Roster[to].tier) return;
        TitleDesign title = Roster[from];
        Roster.RemoveAt(from);
        Roster.Insert(to, title);
        Reveal = title;
        Message = $"Moved {title.label} within {title.Tier.LabelCap}.";
    }

    public void Delete(TitleDesign title)
    {
        if (!Holders(title).Any() && Roster.Remove(title))
            Message = $"Deleted {title.label} from the preview.";
    }

    /// <summary>Snapshot the target by ID so repeat grants replace only its simulated title.</summary>
    public void AssignColonist(int pawnId, string name, bool female, TitleDesign title)
    {
        if (!colonists.TryGetValue(pawnId, out var person))
            colonists[pawnId] = person = new(name, female);
        Assign(person, title);
    }

    public void Assign(PreviewPawn person, TitleDesign title)
    {
        if (title != null && (person.Away || !Roster.Contains(title)))
            return;
        person.Held = title;
        Message = title == null ? $"Revoked {person.Name}’s title." : $"{person.Name} received {person.DisplayName(title)}.";
    }
}
