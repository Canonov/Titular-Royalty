#nullable enable
namespace TitularRoyalty.Titles;

/// <summary>Handles pawn ownership and the effects of changing a held title.</summary>
public static class TitleUtility
{
    extension(Pawn pawn)
    {
        /// <summary>Gets the player faction title even if the pawn has since left the colony.</summary>
        public PlayerTitleDef? PlayerTitle => pawn.royalty?.GetCurrentTitle(Faction.OfPlayer) as PlayerTitleDef;

        /// <summary>Grants an active title directly without awarding vanilla progression rewards.</summary>
        public void GrantTitle(PlayerTitleDef title)
        {
            if (pawn.royalty == null || pawn.PlayerTitle == title) return;
            if (Find.PlayerTitles.Designs.Any(d => d.Title == title))
                pawn.royalty.SetTitle(Faction.OfPlayer, title, grantRewards: false);
        }

        /// <summary>Removes the pawn's player title while leaving other factions' titles intact.</summary>
        public void RevokeTitle()
        {
            if (pawn.PlayerTitle != null)
                pawn.royalty.SetTitle(Faction.OfPlayer, null, grantRewards: false);
        }
    }

    /// <summary>Finds holders of one or all player titles, including world, temporary and dead pawns.</summary>
    public static IEnumerable<Pawn> GetHolders(PlayerTitleDef? title = null) =>
        PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead.Where(p => p.PlayerTitle is { } held && (title == null || title == held));

    /// <summary>Checks whether deleting a title or replacing the entire roster would affect a holder.</summary>
    public static bool HasHolders(PlayerTitleDef? title = null) => GetHolders(title).Any();

    /// <summary>Refreshes work availability, apparel, meditation and eligible heirs after rebuilding live title defs.</summary>
    public static void RefreshTitleHolders()
    {
        foreach (var pawn in PawnsFinder.AllMapsWorldAndTemporary_Alive)
        {
            if (pawn.PlayerTitle is not { } held) continue;
            pawn.apparel?.Notify_TitleChanged();
            pawn.Notify_DisabledWorkTypesChanged();
            MeditationFocusTypeAvailabilityCache.ClearFor(pawn);
            if (held.canBeInherited) pawn.royalty.AssignHeirIfNone(held, Faction.OfPlayer);
        }
    }
}
