using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Preview;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Inspects assignments and simulates individual revocations without obtaining a live pawn.</summary>
internal sealed class Dialog_TitleHolders(TitlePreviewSession session, TitleDesign title)
    : TitleWindow(425, 180 + Math.Min(6, session.Holders(title).Count()) * 54)
{
    private Vector2 scroll;
    private string note = "Jump is only available for colonists on this map.";

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        PreviewPawn[] holders = session.Holders(title).ToArray();
        string count = holders.Length == 1 ? "1 holder" : $"{holders.Length} holders";
        Header(ref layout, $"{title.label}  ·  {count}");
        TitleWidgets.Note(layout.NewRow(40, VerticalJustification.Bottom), note);
        HolderWidgets.List(layout, holders, ref scroll, DrawActions);
    }

    private void DrawActions(Rect row, PreviewPawn person)
    {
        RectDivider actions = Layout(row);
        if (TitleWidgets.Button(actions.NewCol(66), "TR_UI_Jump".Translate(),
            enabled: !person.Away, tip: TitleWidgets.Simulation))
            note = $"Simulated jump to {person.Name} in Greyhaven.";
        if (TitleWidgets.Button(actions, "TR_UI_Revoke".Translate(), ButtonKind.Danger, tip: TitleWidgets.Simulation))
            Open(new Dialog_TitleConfirmation($"Revoke {title.label} from {person.Name}?",
                "Only this assignment will be removed. The title and its other holders stay in place.",
                "TR_UI_Revoke".Translate(), () => session.Assign(person, null)));
    }
}
