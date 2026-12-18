using TitularRoyalty.UI.Controls;
using UnityEngine;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Panels;

/// <summary>Keeps filtering, collapsed categories and both scroll positions local to the editor.</summary>
internal sealed class TitleFeaturePanel(TitleDesign draft)
{
    private const float HeaderHeight = 24, HeaderGap = 7;
    private readonly HashSet<TitleFeatureCategoryDef> folded = [];
    private Vector2 selectedScroll, libraryScroll;
    private string query;
    private (TitleFeatureCategoryDef Category, TitleFeatureDef[] Choices)[] groups;
    private string hint;
    private TitleFeatureDef clicked;

    public void Draw(Rect area, bool compact)
    {
        clicked = null;
        hint = "TR_UI_PointsHint".Translate();
        Label(new Rect(area.x, area.y, area.width, 22), "TR_UI_Selected".Translate());
        area.yMin += 26;
        float height = Mathf.Clamp(FeatureWidgets.Height(draft.features.Count, area.width - 18, compact),
            23, compact ? 64 : 114);
        var chosen = new Rect(area.x, area.y, area.width, height);
        if (draft.features.Count == 0) Note(chosen, "TR_UI_Choose".Translate());
        else
        {
            var view = new Rect(0, 0, chosen.width - 18, FeatureWidgets.Height(draft.features.Count, chosen.width - 18, compact));
            Widgets.BeginScrollView(chosen, ref selectedScroll, view);
            DrawGrid(draft.features, view.width, 0, compact);
            Widgets.EndScrollView();
        }

        area.yMin = chosen.yMax + 6;
        var search = new Rect(area.xMax - 318, area.y, 243, 31);
        Label(new Rect(area.x, area.y, area.width - 323, 31), "TR_UI_Available".Translate());
        string next = Widgets.TextField(search, query ?? "");
        if (next.Length == 0) Label(search.ContractedBy(5), "TR_UI_Search".Translate(), T.Muted, GameFont.Tiny);
        if (Button(new Rect(search.xMax + 6, area.y, 69, 31), "TR_UI_Clear".Translate())) next = "";
        if (query != next) Filter(next);
        area.yMin += 38;
        var hintRect = new Rect(area.x, area.yMax - 22, area.width, 22);
        area.yMax -= 25;
        DrawLibrary(area);
        Label(hintRect, hint, T.Muted, GameFont.Tiny);
        // Delay toggles until both grids have finished iterating over this frame's selection.
        if (clicked != null) draft.ToggleFeature(clicked);
    }

    private void Filter(string next)
    {
        query = next;
        libraryScroll = Vector2.zero;
        groups = DefDatabase<TitleFeatureDef>.AllDefs
            .Where(f => f.category != null && f.label.Contains(query, StringComparison.OrdinalIgnoreCase))
            .GroupBy(f => f.category).OrderBy(g => g.Key.order).Select(g => (g.Key, g.ToArray())).ToArray();
    }

    private void DrawLibrary(Rect area)
    {
        if (groups.Length == 0)
        {
            Note(area, "TR_UI_NoMatches".Translate());
            return;
        }
        float width = area.width - 18;
        float height = groups.Sum(g => HeaderHeight + HeaderGap + (folded.Contains(g.Category) ? 0 : FeatureWidgets.Height(g.Choices.Length, width)));
        libraryScroll.y = Mathf.Clamp(libraryScroll.y, 0, Math.Max(0, height - area.height));
        Widgets.BeginScrollView(area, ref libraryScroll, new Rect(0, 0, width, height));
        float y = 0;
        foreach (var (category, choices) in groups)
        {
            bool closed = folded.Contains(category);
            var header = new Rect(0, y, width, HeaderHeight);
            Widgets.DrawHighlightIfMouseover(header);
            GUI.DrawTexture(new Rect(0, y + 3, 18, 18), closed ? TexButton.Reveal : TexButton.Collapse);
            var caption = header;
            caption.xMin += 20;
            Label(caption, category.LabelCap);
            if (Widgets.ButtonInvisible(header) && !folded.Add(category)) folded.Remove(category);
            y += HeaderHeight + HeaderGap;
            if (closed) continue;
            DrawGrid(choices, width, y, false);
            y += FeatureWidgets.Height(choices.Length, width);
        }
        Widgets.EndScrollView();
    }

    private void DrawGrid(IReadOnlyList<TitleFeatureDef> choices, float width, float y, bool compact)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            var tile = FeatureWidgets.Cell(i, width, y, compact);
            var feature = choices[i];
            bool selected = draft.features.Contains(feature);
            if (FeatureWidgets.FeatureTile(tile, feature, selected)) clicked = feature;
            if (!Mouse.IsOver(tile)) continue;
            var replaced = draft.features.Where(feature.ConflictsWith).ToArray();
            int delta = (selected ? 0 : feature.points) - replaced.Sum(f => f.points);
            string action = selected ? $"Remove {feature.LabelCap}" : replaced.Length == 0 ? $"Add {feature.LabelCap}" :
                "Replaces " + string.Join(", ", replaced.Select(f => f.LabelCap));
            hint = $"{action}  ·  {delta:+0;-0;0} points  ·  {feature.description}";
        }
    }
}
