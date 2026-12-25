#nullable enable
namespace TitularRoyalty.Titles;

/// <summary>Handles pawn ownership and the effects of changing a held title.</summary>
public static class TitleUtility
{
    extension(Pawn pawn)
    {
        public PlayerTitleDef? PlayerTitle => pawn.royalty?.GetCurrentTitle(Faction.OfPlayer) as PlayerTitleDef;
        
        public void GrantPlayerTitle(PlayerTitleDef title)
        {
            if (pawn.royalty == null || pawn.PlayerTitle == title) 
                return;
            
            if (Find.PlayerTitles.Designs.Any(design => design.Title == title))
                pawn.royalty.SetTitle(Faction.OfPlayer, title, grantRewards: false);
        }
        
        public void RevokePlayerTitle()
        {
            if (pawn.PlayerTitle != null)
                pawn.royalty.SetTitle(Faction.OfPlayer, null, grantRewards: false);
        }
    }

    /// <summary>Finds holders of one or all player titles, including world, temporary and dead pawns.</summary>
    public static IEnumerable<Pawn> GetAllPlayerTitleHolders(PlayerTitleDef? title = null)
    {
        return PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead
            .Where(pawn => pawn.PlayerTitle is { } held && (title == null || title == held));
    }

    /// <summary>Checks whether deleting a title or replacing the entire roster would affect a holder.</summary>
    public static bool HasHolders(PlayerTitleDef? title = null) => GetAllPlayerTitleHolders(title).Any();

    /// <summary>Refreshes work availability, apparel, meditation and eligible heirs after rebuilding live title defs.</summary>
    public static void RefreshTitleHolders()
    {
        foreach (Pawn pawn in PawnsFinder.AllMapsWorldAndTemporary_Alive)
        {
            if (pawn.PlayerTitle is not { } held) 
                continue;
            
            pawn.apparel?.Notify_TitleChanged();
            pawn.Notify_DisabledWorkTypesChanged();
            MeditationFocusTypeAvailabilityCache.ClearFor(pawn);
            if (held.canBeInherited) pawn.royalty.AssignHeirIfNone(held, Faction.OfPlayer);
        }
    }
}
