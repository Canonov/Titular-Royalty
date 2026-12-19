using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Only the explicit action invokes a callback. Escape and the header close button cancel.</summary>
internal sealed class Dialog_TitleConfirmation(string title, string message, string confirm, Action accepted,
    Pawn[] holders = null, bool destructive = true)
    : TitleWindow(490, 240 + Math.Min(holders?.Length ?? 0, 5) * 54)
{
    private Vector2 scroll;

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Header(ref layout, title);
        RectDivider buttons = Layout(layout.NewRow(36, VerticalJustification.Bottom));
        if (TitleWidgets.Button(buttons.NewCol(104), "Cancel".Translate()))
            Close();
        if (TitleWidgets.Button(buttons.NewCol(180, HorizontalJustification.Right), confirm,
            destructive ? ButtonKind.Danger : ButtonKind.Primary))
        {
            Close();
            accepted();
        }
        TitleWidgets.Label(layout.NewRow(84), message, wrap: true);
        if (holders != null)
            HolderWidgets.List(layout, holders, ref scroll);
    }

    public static void Delete(Dialog_ManageTitles owner, TitleDesign design)
    {
        owner.RefreshHolders();
        Pawn[] holders = owner.Holders(design);
        if (holders.Length != 0)
            Open(new Dialog_TitleConfirmation(ManagerKeys.TitleInUse.Translate(),
                ManagerKeys.ReassignFirst.Translate(design.label),
                ManagerKeys.ViewHolders.Translate(), () => Open(new Dialog_TitleHolders(owner, design)), holders, false));
        else
            Open(new Dialog_TitleConfirmation(ManagerKeys.ConfirmDelete.Translate(design.label),
                ManagerKeys.DeleteWarning.Translate(),
                ManagerKeys.DeleteTitle.Translate(), () =>
                {
                    if (Find.PlayerTitles.Delete(design))
                        owner.Refresh();
                }));
    }
}
