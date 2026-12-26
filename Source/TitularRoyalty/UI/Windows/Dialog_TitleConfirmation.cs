using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Only the explicit action invokes a callback. Escape and the header close button cancel.</summary>
internal sealed class Dialog_TitleConfirmation(string title, string message, string confirm, Action accepted,
    Pawn[] holders = null, bool destructive = true)
    : TitleWindow(490, 240 + Math.Min(holders?.Length ?? 0, 5) * 54)
{
    private Vector2 scroll;
    private float messageHeight = 84;

    public override Vector2 InitialSize
    {
        get
        {
            Vector2 size = base.InitialSize;
            if (destructive) return size;

            size.x = Math.Min(size.x, 420);
            using var style = new TextBlock(GameFont.Small, TextAnchor.MiddleLeft, true, Color.white);
            messageHeight = Mathf.Ceil(Text.CalcHeight(message, size.x - 2 * Margin));
            float content = 44 + messageHeight + Math.Min(holders?.Length ?? 0, 5) * 54 + 36;
            size.y = Math.Min(size.y, content + 2 * Margin + 3 * TitleTheme.CompactGap);
            return size;
        }
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        DrawHeader(ref layout, title);
        RectDivider buttons = Layout(layout.NewRow(36, VerticalJustification.Bottom));
        float actionWidth = destructive ? 180 : Math.Min(132, (buttons.Rect.width - TitleTheme.CompactGap) / 2);
        Rect action = buttons.NewCol(actionWidth, HorizontalJustification.Right);
        Rect cancel = destructive ? buttons.NewCol(104) : buttons.NewCol(actionWidth, HorizontalJustification.Right);
        if (TitleWidgets.Button(cancel, "Cancel".Translate()))
            Close();
        if (TitleWidgets.Button(action, confirm,
            destructive ? ButtonKind.Danger : ButtonKind.Normal))
        {
            Close();
            accepted();
        }
        TitleWidgets.Label(layout.NewRow(messageHeight), message, wrap: true);
        if (holders != null)
            HolderWidgets.List(layout, holders, ref scroll);
    }

    public static void Delete(Dialog_ManageTitles owner, TitleDesign design)
    {
        owner.RefreshHolders();
        Pawn[] holders = owner.GetDesignHolders(design);
        if (holders.Length != 0)
            OpenWindow(new Dialog_TitleConfirmation(ManagerKeys.TitleInUse.Translate(),
                ManagerKeys.ReassignFirst.Translate(design.label),
                ManagerKeys.ViewHolders.Translate(), () => OpenWindow(new Dialog_TitleHolders(owner, design)), holders, false));
        else
            OpenWindow(new Dialog_TitleConfirmation(ManagerKeys.ConfirmDelete.Translate(design.label),
                ManagerKeys.DeleteWarning.Translate(),
                ManagerKeys.DeleteTitle.Translate(), () =>
                {
                    if (Find.PlayerTitles.Delete(design))
                        owner.Refresh();
                }));
    }
}
