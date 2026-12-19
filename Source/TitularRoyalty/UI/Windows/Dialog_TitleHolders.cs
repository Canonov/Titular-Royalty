using TitularRoyalty.UI.Controls;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Lists all holders, including pawns away from the current map.</summary>
internal sealed class Dialog_TitleHolders(Dialog_ManageTitles owner, TitleDesign title)
    : TitleWindow(425, 180 + Math.Min(6, owner.Holders(title).Length) * 54)
{
    private Vector2 scroll;

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Pawn[] holders = owner.Holders(title);
        Header(ref layout, title.label, "TR_UI_HolderCount".Translate(holders.Length));
        TitleWidgets.Note(layout.NewRow(40, VerticalJustification.Bottom), "TR_UI_JumpHint".Translate());
        HolderWidgets.List(layout, holders, ref scroll, DrawActions);
    }

    private void DrawActions(Rect row, Pawn person)
    {
        RectDivider actions = Layout(row);
        if (TitleWidgets.Button(actions.NewCol(66), "TR_UI_Jump".Translate(),
            enabled: CameraJumper.CanJump(person)))
        {
            Close();
            owner.Close();
            CameraJumper.TryJumpAndSelect(person);
            return;
        }

        if (TitleWidgets.Button(actions, "TR_UI_Revoke".Translate(), ButtonKind.Danger))
            Open(new Dialog_TitleConfirmation("TR_UI_RevokeName".Translate(title.label, person.LabelShortCap),
                "TR_UI_RevokeHint".Translate(), "TR_UI_Revoke".Translate(), () =>
                {
                    if (Find.PlayerTitles.Designs.Contains(title) && person.PlayerTitle == title.Title)
                        person.RevokeTitle();
                    owner.RefreshHolders();
                }));
    }
}
