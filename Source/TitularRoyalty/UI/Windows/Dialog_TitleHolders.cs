using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Lists all holders, including pawns away from the current map.</summary>
internal sealed class Dialog_TitleHolders(Dialog_ManageTitles owner, TitleDesign title)
    : TitleWindow(425, 180 + Math.Min(6, owner.GetDesignHolders(title).Length) * 54)
{
    private Vector2 scroll;

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Pawn[] holders = owner.GetDesignHolders(title);
        DrawHeader(ref layout, title.label, HolderKeys.HolderCount.Translate(holders.Length));
        HolderWidgets.List(layout, holders, ref scroll, DrawActions);
    }

    private void DrawActions(Rect row, Pawn person)
    {
        RectDivider actions = Layout(row);
        if (TitleWidgets.Button(actions.NewCol(66), HolderKeys.Jump.Translate(),
            enabled: CameraJumper.CanJump(person)))
        {
            Close();
            owner.Close();
            CameraJumper.TryJumpAndSelect(person);
            return;
        }

        if (TitleWidgets.Button(actions, HolderKeys.Revoke.Translate(), ButtonKind.Danger))
            OpenWindow(new Dialog_TitleConfirmation(HolderKeys.ConfirmRevoke.Translate(title.label, person.LabelShortCap),
                HolderKeys.RevokeHint.Translate(), HolderKeys.Revoke.Translate(), () =>
                {
                    if (Find.PlayerTitles.Designs.Contains(title) && person.GetPlayerTitle(evenIfInactive: true) == title.Title)
                        person.RevokePlayerTitle();
                    owner.RefreshHolders();
                }));
    }
}
