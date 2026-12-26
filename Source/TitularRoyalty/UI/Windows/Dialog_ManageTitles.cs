using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Highest-first roster. Each tier owns its own reorder group and keyboard grip.</summary>
internal sealed class Dialog_ManageTitles() : TitleWindow(770, 790)
{
    private const float RowHeight = 46, HeadingHeight = 31;
    private const float ScrollBar = 18, RowPadding = 5, GripWidth = 25, GripGap = 6;
    private const float EditWidth = 55, GrantWidth = 62, CountWidth = 66;
    private readonly Dictionary<TitleTiers, int> groups = [];
    private Vector2 scroll;
    private TitleDesign focused;
    private TitleDesign dragged;
    private readonly TitleManager manager = Find.PlayerTitles;
    private readonly List<TitleDesign> rows = [];
    private Dictionary<PlayerTitleDef, Pawn[]> holders;
    private TitleDesign reveal;

    public int HolderCount => holders.Values.Sum(group => group.Length);
    public bool Full { get; private set; }
    private readonly HashSet<TitleDesign> needsRepair = [];

    public override void PostOpen()
    {
        base.PostOpen();
        Refresh();
    }

    /// <summary>Snapshot the paused roster after a change, grouping all holders in one world scan.</summary>
    public void Refresh(TitleDesign changed = null)
    {
        rows.Clear();
        rows.AddRange(manager.Designs.Reverse());
        
        needsRepair.Clear();
        needsRepair.AddRange(rows.Where(design => !design.Valid));
        
        reveal = changed;
        focused = null;
        groups.Clear();
        RefreshHolders();
    }

    public void RefreshHolders()
    {
        holders = TitleUtility.GetAllPlayerTitleHolders().Distinct()
            .GroupBy(pawn => pawn.GetPlayerTitle(evenIfInactive: true))
            .ToDictionary(group => group.Key, group => group.ToArray());
        Full = holders.Keys.Union(manager.Designs.Select(d => d.Title)).Count() >= TitlePool.Capacity;
    }

    public Pawn[] GetDesignHolders(TitleDesign title) => holders.GetValueOrDefault(title.Title, Array.Empty<Pawn>());

    private void Move(int from, int to)
    {
        if (from < 0 || from >= rows.Count || to < 0 || to >= rows.Count)
            return;

        TitleDesign title = rows[from];
        if (!manager.MoveTo(title, rows.Count - 1 - to))
            return;

        rows.RemoveAt(from);
        rows.Insert(to, title);
        reveal = title;
    }

    public override void ExtraOnGUI()
    {
        if (dragged != null && ReorderableWidget.Dragging && Find.WindowStack.GetsInput(this))
            TitleRowWidgets.DragPreview(dragged);
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        DrawHeader(ref layout);

        TitleWidgets.Note(layout.NewRow(25, VerticalJustification.Bottom), Full
            ? ManagerKeys.CapacityHint.Translate()
            : ManagerKeys.ReorderHint.Translate());
        Rect heading = layout.NewRow(20);
        heading.width -= ScrollBar;
        var columns = GetColumns(heading.ContractedBy(RowPadding, 0));
        TitleWidgets.Label(columns.Identity, ManagerKeys.TitleColumn.Translate(), TitleTheme.Muted, GameFont.Tiny);
        TitleWidgets.Label(columns.Count, CommonKeys.Holders.Translate(),
            TitleTheme.Muted, GameFont.Tiny, TextAnchor.MiddleCenter);
        DrawRoster(layout);
    }

    private (Rect Identity, Rect Count, Rect Edit, Rect Grant, Rect Delete) GetColumns(Rect row)
    {
        row.xMin += GripWidth + GripGap;
        RectDivider cols = Layout(row);
        Rect delete = cols.NewCol(TitleTheme.Hit, HorizontalJustification.Right);
        Rect grant = cols.NewCol(GrantWidth, HorizontalJustification.Right);
        Rect edit = cols.NewCol(EditWidth, HorizontalJustification.Right);
        Rect count = cols.NewCol(CountWidth, HorizontalJustification.Right);
        return (cols.Rect, count, edit, grant, delete);
    }

    private void DrawRoster(Rect area)
    {
        if (Event.current.type == EventType.Repaint)
            dragged = null;
        if (rows.Count == 0)
        {
            TitleWidgets.Label(area, CommonKeys.EmptyRoster.Translate(), TitleTheme.Muted, align: TextAnchor.UpperCenter);
            return;
        }

        HandleKeyboardMove();

        int tiers = CountTiersAndReveal(area.height);

        var view = new Rect(0, 0, area.width - ScrollBar, rows.Count * RowHeight + tiers * HeadingHeight);
        scroll.y = Mathf.Clamp(scroll.y, 0, Math.Max(0, view.height - area.height));
        Widgets.BeginScrollView(area, ref scroll, view);
        float top = 0;
        for (int start = 0; start < rows.Count;)
        {
            int end = start + 1;
            while (end < rows.Count && rows[end].tier == rows[start].tier)
                end++;
            TitleWidgets.Heading(new Rect(0, top, view.width, HeadingHeight), rows[start].TierLabel);
            top += HeadingHeight;
            DrawTier(start, end, top, view.width);
            top += (end - start) * RowHeight;
            start = end;
        }
        Widgets.EndScrollView();
    }

    private void DrawTier(int start, int end, float y, float width)
    {
        TitleTiers tier = rows[start].tier;
        // Verse allocates IDs on repaint. Mouse events must use the last registered ID.
        if (end - start > 1 && Event.current.type == EventType.Repaint)
            groups[tier] = ReorderableWidget.NewGroup((from, insert) =>
                Move(start + from, start + (insert > from ? insert - 1 : insert)),
                ReorderableDirection.Vertical, new Rect(0, y, width, RowHeight * (end - start)), 2);

        for (int i = start; i < end; i++)
        {
            var row = new Rect(0, y + (i - start) * RowHeight, width, RowHeight);
            if (i % 2 == 1)
                Widgets.DrawBoxSolid(row, new Color(1, 1, 1, .03f));
            if (!ReorderableWidget.Dragging)
                Widgets.DrawHighlightIfMouseover(row);
            DrawRow(row.ContractedBy(RowPadding, 2), rows[i], end - start > 1);
        }
    }

    private void DrawRow(Rect row, TitleDesign title, bool movable)
    {
        HandleRowInput(row, title);

        DrawGrip(row, title, movable);

        (Rect columnRect, Rect count, Rect edit, Rect grant, Rect delete) = GetColumns(row.ContractedBy(0, 5));
        
        if (TitleRowWidgets.DeleteButton(delete, title.label))
            Dialog_TitleConfirmation.Delete(this, title);
        
        if (TitleWidgets.Button(grant, CommonKeys.Grant.Translate()))
            BeginGrant(title);
        
        if (TitleWidgets.Button(edit, CommonKeys.Edit.Translate()))
            OpenWindow(new Dialog_TitleEditor(this, title));

        int total = GetDesignHolders(title).Length;
        if (!ReorderableWidget.Dragging && Mouse.IsOver(count))
        {
            TooltipHandler.TipRegion(count, total == 0 
                ? CommonKeys.NoHolders.Translate() 
                : string.Join("\n", GetDesignHolders(title).Select(p => $"{p.LabelShortCap} · {HolderWidgets.Location(p)}")));
        }
        
        if (TitleWidgets.Button(count, (total == 0 ? "–" : total.ToString()) + "  ›", ButtonKind.Bare))
        {
            OpenWindow(new Dialog_TitleHolders(this, title));
        }
        
        Rect identity = columnRect.ExpandedBy(0, 5);
        if (needsRepair.Contains(title))
        {
            var warning = new Rect(identity.x, identity.y, 16, identity.height);
            TitleWidgets.Label(warning, "!", TitleTheme.Warning);
            TooltipHandler.TipRegion(warning, ManagerKeys.Repair.Translate());
            identity.xMin += 16;
        }
        TitleRowWidgets.Identity(identity, title);
    }

    private void DrawHeader(ref RectDivider layout)
    {
        RectDivider header = Layout(GetHeaderArea(ref layout, Faction.OfPlayer.def.FactionIcon, Faction.OfPlayer.Color));
        Rect create = header.NewCol(106, HorizontalJustification.Right);
        Rect presets = header.NewCol(123, HorizontalJustification.Right);
        Rect sets = header.NewCol(115, HorizontalJustification.Right);
        if (TitleWidgets.Button(sets.ContractedBy(0, 10), "TR_UI.Icons.Set".Translate()))
            OpenWindow(new Dialog_TitleIconSets());
        DrawCaption(header, Faction.OfPlayer.Name, ManagerKeys.TitleCount.Translate(rows.Count, TitlePool.Capacity));
        if (TitleWidgets.Button(create.ContractedBy(0, 10),
            Full ? ManagerKeys.RosterFull.Translate() : ManagerKeys.NewTitle.Translate(), enabled: !Full))
            OpenWindow(new Dialog_TitleEditor(this));
        if (TitleWidgets.Button(presets.ContractedBy(0, 10), PresetKeys.RealmPresets.Translate()))
            OpenWindow(new Dialog_RealmPresets(this));
    }

    private void HandleKeyboardMove()
    {
        if (Event.current.type == EventType.KeyDown && focused != null &&
            !ReorderableWidget.Dragging && Find.WindowStack.CurrentWindowGetsInput &&
            Event.current.keyCode is KeyCode.UpArrow or KeyCode.DownArrow)
        {
            int from = rows.IndexOf(focused);
            Move(from, from + (Event.current.keyCode == KeyCode.UpArrow ? -1 : 1));
            Event.current.Use();
        }
    }

    private int CountTiersAndReveal(float viewportHeight)
    {
        int tiers = 0;
        for (int i = 0; i < rows.Count; i++)
        {
            if (i == 0 || rows[i - 1].tier != rows[i].tier)
                tiers++;
            if (rows[i] != reveal)
                continue;
            float y = tiers * HeadingHeight + i * RowHeight;
            scroll.y = i == 0 ? 0 : Mathf.Clamp(scroll.y, y + RowHeight - viewportHeight, y);
            reveal = null;
        }

        return tiers;
    }

    private void DrawGrip(Rect row, TitleDesign title, bool movable)
    {
        var grip = new Rect(row.x, row.y, GripWidth, row.height);
        if (movable && groups.TryGetValue(title.tier, out int group))
        {
            if (Mouse.IsOver(grip) && Event.current.type == EventType.MouseDown)
                focused = title;
            if (focused == title && !ReorderableWidget.Dragging)
                Widgets.DrawBoxSolid(grip, TitleTheme.Selected);
            // Register the entire row for the drop line, but only let the grip start a drag.
            if ((Event.current.type != EventType.MouseDown || Mouse.IsOver(grip)) &&
                ReorderableWidget.Reorderable(group, row, highlightDragged: false))
                dragged = title;
            if (!ReorderableWidget.Dragging)
                TooltipHandler.TipRegion(grip, ManagerKeys.ReorderHint.Translate());
        }
        using (new TextBlock(movable ? TitleTheme.Muted : TitleTheme.Line))
            Widgets.DrawTextureFitted(grip.ContractedBy(4), TexButton.DragHash, 1);
    }

    private void BeginGrant(TitleDesign title)
    {
        Close();
        Find.Targeter.BeginTargeting(TargetingParameters.ForColonist(), target =>
        {
            if (target.Pawn is { } pawn && manager.Designs.Contains(title))
                pawn.GrantPlayerTitle(title.Title);
        }, highlightAction: null, targetValidator: null, actionWhenFinished: () => OpenWindow(this), onGuiAction: _ =>
            Widgets.MouseAttachedLabel(title.label));
    }

    private void HandleRowInput(Rect row, TitleDesign title)
    {
        if (Event.current.type != EventType.MouseDown || !Mouse.IsOver(row)) 
            return;
        
        focused = null;
        
        if (Event.current.button != 1) 
            return;
        
        Event.current.Use();
        OpenWindow(new FloatMenu([
            new FloatMenuOption(CommonKeys.Edit.Translate(), () => OpenWindow(new Dialog_TitleEditor(this, title))),
            new FloatMenuOption(CommonKeys.Grant.Translate(), () => BeginGrant(title)),
            new FloatMenuOption(CommonKeys.Holders.Translate(), () => OpenWindow(new Dialog_TitleHolders(this, title))),
            new FloatMenuOption(CommonKeys.Delete.Translate(), () => Dialog_TitleConfirmation.Delete(this, title))
        ]));
    }
}
