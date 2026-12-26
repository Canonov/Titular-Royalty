namespace TitularRoyalty.Titles;

/// <summary>Maps stable save slots to generated royal titles and updates faction title lists.</summary>
public static class TitlePool
{
    public const int Capacity = 50;

    /// <summary>Returns the permanent def name for a one-based slot.</summary>
    public static string GetDefName(int slot) => $"TR_PlayerTitle_{slot:00}";

    /// <summary>Resolves the same def that vanilla royalty trackers serialize.</summary>
    public static PlayerTitleDef GetDefFromSlot(int slot)
    {
        return (PlayerTitleDef)DefDatabase<RoyalTitleDef>.GetNamed(GetDefName(slot));
    }

    /// <summary>Returns the lowest free slot, or zero when all slots are occupied.</summary>
    public static int GetAvailableSlot(IReadOnlyList<TitleDesign> designs)
    {
        var occupied = TitleUtility.GetAllPlayerTitleHolders()
            .Select(pawn => pawn.GetPlayerTitle(evenIfInactive: true))
            .ToHashSet();
        
        for (int slot = 1; slot <= Capacity; slot++)
        {
            if (designs.All(design => design.slot != slot) && !occupied.Contains(GetDefFromSlot(slot)))
                return slot;
        }
        
        return 0;
    }

    /// <summary>Applies designs in ascending seniority and clears slots unused in this game.</summary>
    public static void Rebuild(IReadOnlyList<TitleDesign> designs)
    {
        var active = new List<PlayerTitleDef>(designs.Count);
        foreach (TitleDesign design in designs)
        {
            PlayerTitleDef title = design.Title;
            active.Add(title);
            title.ApplyDesign(design, active.Count * 100);
        }
        for (int slot = 1; slot <= Capacity; slot++)
        {
            PlayerTitleDef title = GetDefFromSlot(slot);
            if (!active.Contains(title)) title.Reset();
        }

        foreach (FactionDef factionDef in DefDatabase<FactionDef>.AllDefs.Where(def => def.isPlayer))
        {
            Refresh(factionDef.RoyalTitlesAllInSeniorityOrderForReading);
            Refresh(factionDef.RoyalTitlesAwardableInSeniorityOrderForReading);
        }

        return;

        void Refresh(List<RoyalTitleDef> list)
        {
            list.RemoveAll(titleDef => titleDef is PlayerTitleDef);
            list.AddRange(active);
            list.SortBy(titleDef => titleDef.seniority);
        }
    }
}
