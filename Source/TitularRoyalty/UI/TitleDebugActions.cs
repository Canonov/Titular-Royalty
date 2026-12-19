using LudeonTK;
using TitularRoyalty.UI.Windows;

namespace TitularRoyalty.UI;

internal static class TitleDebugActions
{
    [DebugAction("Titular Royalty", "Manage titles (live)", requiresRoyalty: true,
        allowedGameStates = AllowedGameStates.PlayingOnMap)]
    private static void ManageTitles() => Find.WindowStack.Add(new Dialog_ManageTitles());
}
