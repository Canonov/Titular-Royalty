using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Preview;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Only the explicit action invokes a callback. Escape and the header close button cancel.</summary>
internal sealed class Dialog_TitleConfirmation(string title, string message, string confirm, Action accepted,
    PreviewPawn[] holders = null, bool destructive = true)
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
            destructive ? ButtonKind.Danger : ButtonKind.Primary, tip: TitleWidgets.Simulation))
        {
            Close();
            accepted();
        }
        TitleWidgets.Label(layout.NewRow(84), message, wrap: true);
        if (holders != null)
            HolderWidgets.List(layout, holders, ref scroll);
    }

    public static void Delete(TitlePreviewSession session, TitleDesign design)
    {
        PreviewPawn[] holders = session.Holders(design).ToArray();
        if (holders.Length != 0)
            Open(new Dialog_TitleConfirmation("TR_UI_Blocked".Translate(),
                $"To delete {design.label}, revoke or reassign every holder, including those away from Greyhaven.",
                "TR_UI_ViewHolders".Translate(), () => Open(new Dialog_TitleHolders(session, design)), holders, false));
        else
            Open(new Dialog_TitleConfirmation($"Delete {design.label}?",
                $"{design.Tier.LabelCap}  ·  No holders\nThis removes the title and its settings from Greyhaven.",
                "TR_UI_Delete".Translate(), () => session.Delete(design)));
    }
}
