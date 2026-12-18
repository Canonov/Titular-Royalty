using LudeonTK;

namespace TitularRoyalty.UI.Preview;

/// <summary>Only entry point for the v9 sandbox. Normal map, throne and staff actions stay unchanged.</summary>
internal static class TitlePreviewActions
{
    [DebugAction("Titular Royalty", "Preview title UI (v9)", requiresRoyalty: true,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void Preview()
    {
        var session = new TitlePreviewSession();
        Find.WindowStack.Add(new Windows.Dialog_ManageTitles(session));
    }
}
