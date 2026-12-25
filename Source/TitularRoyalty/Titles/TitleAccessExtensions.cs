using Prepatcher;

namespace TitularRoyalty.Titles;

/// <summary>Exposes the game component through Waylith injection and Find.PlayerTitles.</summary>
public static class TitleAccessExtensions
{
    /// <summary>Waylith replaces this accessor with a read of the injected game component.</summary>
    [PrepatcherField, InjectComponent]
    private static TitleManager GetTitles(Game game) => throw new InvalidOperationException("Game.PlayerTitles was not injected.");

    extension(Game game)
    {
        public TitleManager PlayerTitles => GetTitles(game);
    }
    extension(Find)
    {
        public static TitleManager PlayerTitles => Current.Game?.PlayerTitles;
    }
}
