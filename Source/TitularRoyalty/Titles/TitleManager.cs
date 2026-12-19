using TitularRoyalty.Localisation.UI;

namespace TitularRoyalty;

/// <summary>Owns the ordered designs for one game and coordinates changes to runtime titles.</summary>
/// <remarks>Keep this namespace stable. Scribe stores the component's full type name.</remarks>
public sealed class TitleManager : GameComponent
{
    private List<TitleDesign> designs = [];
    public IReadOnlyList<TitleDesign> Designs => designs;

    public TitleManager(Game game) { }

    /// <summary>Persists the roster in ascending rank order, including its slot assignments.</summary>
    public override void ExposeData() => Scribe_Collections.Look(ref designs, "TRDesigns", LookMode.Deep);

    /// <summary>Seeds a new game with independent copies of the Kingdom titles.</summary>
    public override void StartedNewGame() => Initialize(newGame: true);

    /// <summary>Restores the saved roster, including an intentionally empty one.</summary>
    public override void LoadedGame() => Initialize(newGame: false);

    private void Initialize(bool newGame)
    {
        if (!ModsConfig.RoyaltyActive) return;
        Faction.OfPlayer.allowGoodwillRewards = Faction.OfPlayer.allowRoyalFavorRewards = false;
        designs ??= new List<TitleDesign>();
        
        if (newGame)
            Replace(DefDatabase<RealmTypeDef>.GetNamed("RealmType_Kingdom"));
        else
            ApplyChanges();
    }

    private static bool RejectIfHeld(PlayerTitleDef title = null)
    {
        var names = TitleUtility.GetHolders(title).Select(p => p.LabelShort).ToArray();
        if (names.Length == 0) return false;
        Messages.Message(ManagerKeys.HeldTitles.Translate(string.Join(", ", names)), MessageTypeDefOf.RejectInput);
        return true;
    }

    /// <summary>Validates and copies a preset into an unheld roster. Failure leaves the roster intact.</summary>
    public bool Replace(RealmTypeDef preset)
    {
        if (designs.Count > 0 && RejectIfHeld()) return false;
        if (!TryPreparePreset(preset, out List<TitleDesign> incomingDesigns)) return false;
        designs = incomingDesigns;
        ApplyChanges();
        return true;
    }

    internal static bool CanReplace(RealmTypeDef preset) =>
        preset?.titles is { Count: > 0 and <= TitlePool.Capacity } titles && titles.All(d => d?.Valid == true);

    private static bool TryPreparePreset(RealmTypeDef preset, out List<TitleDesign> incoming)
    {
        incoming = null;
        if (!CanReplace(preset))
        {
            Messages.Message(PresetKeys.InvalidPreset.Translate(), MessageTypeDefOf.RejectInput);
            return false;
        }

        incoming = preset.titles.Select(d => d.Copy()).ToList();
        for (int i = 0; i < incoming.Count; i++)
            incoming[i].slot = i + 1;
        return true;
    }

    /// <summary>Recheck the exact pawn and title pairs approved by the player before releasing any slot.</summary>
    internal bool ReplaceAndRevoke(RealmTypeDef preset, IReadOnlyDictionary<Pawn, PlayerTitleDef> reviewed)
    {
        if (!TryPreparePreset(preset, out List<TitleDesign> incomingDesigns)) return false;

        IEnumerable<Pawn> currentHolders = TitleUtility.GetHolders().Distinct();

        foreach (Pawn pawn in currentHolders)
        {
            if (pawn.PlayerTitle == reviewed[pawn])
                pawn.RevokeTitle();
        }

        if (RejectIfHeld()) return false;
        designs = incomingDesigns;
        ApplyChanges();
        return true;
    }

    /// <summary>Releases a roster entry only when no pawn holds its slot.</summary>
    public bool Delete(TitleDesign design)
    {
        if (!designs.Contains(design) || RejectIfHeld(design.Title)) return false;
        designs.Remove(design);
        ApplyChanges();
        return true;
    }

    /// <summary>Commits a valid draft. New and retiered titles enter at the top of their tier.</summary>
    /// <returns>False for an invalid draft, a stale slot or a full pool on creation.</returns>
    public bool Save(TitleDesign draft)
    {
        if (!draft.Valid) return false;
        if (draft.slot == 0)
        {
            draft.slot = TitlePool.GetAvailableSlot(designs);
            if (draft.slot == 0) return false;
            designs.Add(draft);
        }
        else
        {
            int index = designs.FindIndex(d => d.slot == draft.slot);
            if (index < 0) return false;
            if (designs[index].tier == draft.tier)
                designs[index] = draft;
            else
            {
                designs.RemoveAt(index);
                designs.Add(draft);
            }
        }
        ApplyChanges();
        return true;
    }

    /// <summary>Checks for an adjacent rank in the same tier. Positive one moves up.</summary>
    public bool CanMove(TitleDesign design, int delta)
    {
        int index = designs.IndexOf(design);
        return index >= 0 && delta is -1 or 1 && designs.ElementAtOrDefault(index + delta)?.tier == design.tier;
    }

    /// <summary>Swaps adjacent ranks within a tier without changing either slot.</summary>
    public void Move(TitleDesign design, int delta)
    {
        if (CanMove(design, delta))
            MoveTo(design, designs.IndexOf(design) + delta);
    }

    /// <summary>Moves a title to a final index in ascending storage order, rebuilding the pool once.</summary>
    public bool MoveTo(TitleDesign design, int destinationIndex)
    {
        int from = designs.IndexOf(design);
        if (from < 0 || from == destinationIndex || destinationIndex < 0 || destinationIndex >= designs.Count ||
            designs[destinationIndex].tier != design.tier)
            return false;

        designs.RemoveAt(from);
        designs.Insert(destinationIndex, design);
        ApplyChanges();
        return true;
    }

    /// <summary>Preserves manual order within each tier and synchronizes defs, holders and thoughts.</summary>
    public void ApplyChanges()
    {
        if (!ModsConfig.RoyaltyActive) return;
        
        TitleDesign[] ordered = designs.OrderBy(d => d.tier).ToArray();
        designs.Clear();
        designs.AddRange(ordered);
        TitlePool.Rebuild(designs);
        TitleThoughtUtility.Notify_TitlesChanged();
        TitleUtility.RefreshTitleHolders();
    }
}
