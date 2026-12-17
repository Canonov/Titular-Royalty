using UnityEngine;

namespace TitularRoyalty;

/// <summary>Offers active titles for the pawn targeted by the staff.</summary>
public sealed class Dialog_ChooseTitles : Window
{
    private readonly Pawn pawn;
    private Vector2 scroll;

    public Dialog_ChooseTitles(Pawn targPawn)
    {
        pawn = targPawn;
        doCloseX = doCloseButton = closeOnClickedOutside = true;
    }

    public override Vector2 InitialSize => new(200, 500);

    /// <summary>Grants the selected rank and disambiguates duplicate gendered labels.</summary>
    public override void DoWindowContents(Rect rect)
    {
        Widgets.Label(new Rect(0, 0, rect.width - 24, 30), "TR_choosetitle".Translate());
        var designs = Find.PlayerTitles.Designs;
        var view = new Rect(0, 0, rect.width - 18, designs.Count * 34);
        Widgets.BeginScrollView(new Rect(0, 32, rect.width, rect.height - 78), ref scroll, view);
        for (int i = 0; i < designs.Count; i++)
        {
            var title = designs[^(i + 1)].Title;
            var row = new Rect(0, i * 34, view.width, 32);
            string label = title.GetLabelFor(pawn);
            if (label != title.label && designs.Any(d => d.Title != title && d.Title.GetLabelFor(pawn) == label))
                label += $" ({title.label})";
            TooltipHandler.TipRegion(row, label);
            if (!Widgets.ButtonText(row, label.Truncate(row.width - 12))) continue;
            pawn.GrantTitle(title);
            Close();
            break;
        }
        Widgets.EndScrollView();
    }
}
