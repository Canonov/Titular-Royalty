using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Preview;
using UnityEngine;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Windows;

/// <summary>Highest-first roster. Each tier owns its own reorder group and keyboard grip.</summary>
internal sealed class Dialog_ManageTitles(TitlePreviewSession session) : TitleWindow(644, 790)
{
    private const float RowHeight = 46, HeadingHeight = 31;
    private const float ScrollBar = 18, RowPadding = 5, GripWidth = 25, GripGap = 6;
    private const float EditWidth = 55, GrantWidth = 62, CountWidth = 66;
    private readonly Dictionary<TitleTiers, int> groups = [];
    private Vector2 scroll;
    private TitleDesign focused;
    private TitleDesign dragged;
    private readonly PreviewPawn staffTarget = session.People.First(p => p.Name == "Mira");

    public override void ExtraOnGUI()
    {
        if (dragged != null && ReorderableWidget.Dragging && Find.WindowStack.GetsInput(this))
            TitleRowWidgets.DragPreview(dragged);
    }

    public override void DoWindowContents(Rect inRect)
    {
        var layout = Layout(inRect);
        var header = Layout(HeaderArea(ref layout, true));
        Rect create = header.NewCol(106, HorizontalJustification.Right);
        Rect presets = header.NewCol(123, HorizontalJustification.Right);
        Rect staff = header.NewCol(36, HorizontalJustification.Right);
        if (IconButton(staff.ContractedBy(0, 10), Styling.TitleArt.Staff,
            "TR_UI_Staff".Translate(staffTarget.Name) + "\n" + Simulation))
            Open(new Dialog_ChooseTitles(session, staffTarget));
        Caption(header, "Greyhaven", $"{session.Roster.Count} / {TitlePool.Capacity} titles");
        if (Button(create.ContractedBy(0, 10), session.Full ? "TR_UI_Full".Translate() : "TR_New".Translate(), enabled: !session.Full))
            Open(new Dialog_TitleEditor(session));
        if (Button(presets.ContractedBy(0, 10), "TR_Presets".Translate()))
            Open(new Dialog_RealmPresets(session));

        Note(layout.NewRow(25, VerticalJustification.Bottom), session.Full
            ? "TR_UI_Capacity".Translate()
            : session.Message ?? "Highest first. Drag within a tier or use the arrow keys on a grip. All changes are simulated.");
        Rect heading = layout.NewRow(20);
        heading.width -= ScrollBar;
        var columns = Columns(heading.ContractedBy(RowPadding, 0));
        Label(columns.Identity, "TR_Name".Translate(), T.Muted, GameFont.Tiny);
        Label(columns.Count, "TR_UI_Holders".Translate(), T.Muted, GameFont.Tiny, TextAnchor.MiddleCenter);
        DrawRoster(layout);
    }

    private (Rect Identity, Rect Count, Rect Edit, Rect Grant, Rect Delete) Columns(Rect row)
    {
        row.xMin += GripWidth + GripGap;
        var cols = Layout(row);
        Rect delete = cols.NewCol(T.Hit, HorizontalJustification.Right);
        Rect grant = cols.NewCol(GrantWidth, HorizontalJustification.Right);
        Rect edit = cols.NewCol(EditWidth, HorizontalJustification.Right);
        Rect count = cols.NewCol(CountWidth, HorizontalJustification.Right);
        return (cols.Rect, count, edit, grant, delete);
    }

    private void DrawRoster(Rect area)
    {
        if (Event.current.type == EventType.Repaint) dragged = null;
        var rows = session.Roster;
        if (rows.Count == 0)
        {
            Label(area, "TR_UI_Empty".Translate(), T.Muted, align: TextAnchor.UpperCenter);
            return;
        }

        if (Event.current.type == EventType.KeyDown && focused != null && !ReorderableWidget.Dragging && Find.WindowStack.CurrentWindowGetsInput &&
            Event.current.keyCode is KeyCode.UpArrow or KeyCode.DownArrow)
        {
            int from = rows.IndexOf(focused);
            session.Move(from, from + (Event.current.keyCode == KeyCode.UpArrow ? -1 : 1));
            Event.current.Use();
        }

        int tiers = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            if (i == 0 || rows[i - 1].tier != rows[i].tier) tiers++;
            if (rows[i] != session.Reveal) continue;
            float y = tiers * HeadingHeight + i * RowHeight;
            scroll.y = i == 0 ? 0 : Mathf.Clamp(scroll.y, y + RowHeight - area.height, y);
            session.Reveal = null;
        }

        var view = new Rect(0, 0, area.width - ScrollBar, rows.Count * RowHeight + tiers * HeadingHeight);
        scroll.y = Mathf.Clamp(scroll.y, 0, Math.Max(0, view.height - area.height));
        Widgets.BeginScrollView(area, ref scroll, view);
        float top = 0;
        for (int start = 0; start < rows.Count;)
        {
            int end = start + 1;
            while (end < rows.Count && rows[end].tier == rows[start].tier) end++;
            Heading(new Rect(0, top, view.width, HeadingHeight), rows[start].Tier.LabelCap);
            top += HeadingHeight;
            DrawTier(start, end, top, view.width);
            top += (end - start) * RowHeight;
            start = end;
        }
        Widgets.EndScrollView();
    }

    private void DrawTier(int start, int end, float y, float width)
    {
        var tier = session.Roster[start].tier;
        // Verse allocates IDs on repaint. Mouse events must use the last registered ID.
        if (end - start > 1 && Event.current.type == EventType.Repaint)
            groups[tier] = ReorderableWidget.NewGroup((from, insert) =>
                session.Move(start + from, start + (insert > from ? insert - 1 : insert)),
                ReorderableDirection.Vertical, new Rect(0, y, width, RowHeight * (end - start)), 2);

        for (int i = start; i < end; i++)
        {
            var row = new Rect(0, y + (i - start) * RowHeight, width, RowHeight);
            if (i % 2 == 1) Widgets.DrawBoxSolid(row, new Color(1, 1, 1, .03f));
            if (!ReorderableWidget.Dragging) Widgets.DrawHighlightIfMouseover(row);
            DrawRow(row.ContractedBy(RowPadding, 2), session.Roster[i], end - start > 1);
        }
    }

    private void DrawRow(Rect row, TitleDesign title, bool movable)
    {
        void Edit() => Open(new Dialog_TitleEditor(session, title));
        void Grant()
        {
            Close();
            Find.Targeter.BeginTargeting(TargetingParameters.ForColonist(), target =>
            {
                if (target.Pawn is { } pawn)
                    session.AssignColonist(pawn.thingIDNumber, pawn.LabelShortCap, pawn.gender == Gender.Female, title);
            }, highlightAction: null, targetValidator: null, actionWhenFinished: () => Open(this), onGuiAction: _ =>
                Widgets.MouseAttachedLabel($"PREVIEW · {title.label}"));
        }
        void Holders() => Open(new Dialog_TitleHolders(session, title));
        void Delete() => Dialog_TitleConfirmation.Delete(session, title);

        if (Event.current.type == EventType.MouseDown && Mouse.IsOver(row))
        {
            focused = null;
            if (Event.current.button == 1)
            {
                Event.current.Use();
                Open(new FloatMenu([new("TR_Edit".Translate(), Edit), new("TR_Grant".Translate(), Grant), new("TR_UI_Holders".Translate(), Holders), new("Delete…", Delete)]));
            }
        }

        var grip = new Rect(row.x, row.y, GripWidth, row.height);
        if (movable && groups.TryGetValue(title.tier, out int group))
        {
            if (Mouse.IsOver(grip) && Event.current.type == EventType.MouseDown) focused = title;
            if (focused == title && !ReorderableWidget.Dragging) Widgets.DrawBoxSolid(grip, T.Selected);
            // Register the entire row for the drop line, but only let the grip start a drag.
            if ((Event.current.type != EventType.MouseDown || Mouse.IsOver(grip)) &&
                ReorderableWidget.Reorderable(group, row, highlightDragged: false)) dragged = title;
            if (!ReorderableWidget.Dragging) TooltipHandler.TipRegion(grip, "Drag within tier or focus and use ↑ / ↓.\n" + Simulation);
        }
        using (new TextBlock(movable ? T.Muted : T.Line))
            Widgets.DrawTextureFitted(grip.ContractedBy(4), TexButton.DragHash, 1);

        var cols = Columns(row.ContractedBy(0, 5));
        if (TitleRowWidgets.DeleteButton(cols.Delete, title.label)) Delete();
        if (Button(cols.Grant, "TR_Grant".Translate(), tip: Simulation)) Grant();
        if (Button(cols.Edit, "TR_Edit".Translate())) Edit();
        Rect count = cols.Count;
        int total = session.People.Count(p => p.Held == title);
        if (!ReorderableWidget.Dragging && Mouse.IsOver(count))
            TooltipHandler.TipRegion(count, total == 0 ? "TR_UI_Unheld".Translate() :
                string.Join("\n", session.Holders(title).Select(p => $"{p.Name} · {p.Location}")));
        if (Button(count, (total == 0 ? "–" : total.ToString()) + "  ›", ButtonKind.Bare)) Holders();
        TitleRowWidgets.Identity(cols.Identity.ExpandedBy(0, 5), title);
    }
}
