using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Panels;

/// <summary>Keeps filtering, collapsed categories and both scroll positions local to the editor.</summary>
internal sealed class TitleFeaturePanel(TitleDesign draft)
{
    private const float HeaderHeight = 24, HeaderGap = 7;
    private readonly HashSet<TitleFeatureCategoryDef> folded = [];
    private Vector2 selectedScroll, libraryScroll;
    private string query;
    private (TitleFeatureCategoryDef Category, TitleFeatureDef[] Choices)[] categoriesWithChoices;
    private string hint;
    private TitleFeatureDef clicked, hovered, hoveredThisFrame;
    private readonly Dictionary<TitleFeatureDef, string> replacements = [];

    /// <summary>Cache replacement labels for the current draft, including choices hidden by search.</summary>
    private string ReplacementLabel(TitleFeatureDef feature)
    {
        if (replacements.TryGetValue(feature, out string label)) return label;
        string[] names = draft.features.Where(feature.ConflictsWith)
            .Select(choice => choice.LabelCap.ToString()).ToArray();
        return replacements[feature] = names.Length == 0 ? null :
            FeatureKeys.ReplaceFeatures.Translate(string.Join(", ", names)).ToString();
    }

    public void Draw(Rect area, bool compact)
    {
        clicked = null;
        hoveredThisFrame = null;
        hint = FeatureKeys.PointsHint.Translate();
        DrawSelection(ref area, compact);
        DrawSearch(ref area);

        var hintRect = new Rect(area.x, area.yMax - 22, area.width, 22);
        area.yMax -= 25;
        DrawLibrary(area);
        TitleWidgets.Label(hintRect, hint, TitleTheme.Muted, GameFont.Tiny);
        // Delay toggles until both grids have finished iterating over this frame's selection.
        hovered = hoveredThisFrame;
        if (clicked != null)
        {
            draft.ToggleFeature(clicked);
            replacements.Clear();
            hovered = null;
        }
    }

    private void Filter(string next)
    {
        query = next;
        libraryScroll = Vector2.zero;
        categoriesWithChoices = DefDatabase<TitleFeatureDef>.AllDefs
            .Where(TitleValidation.UsableFeature)
            .Where(feature => feature.label.Contains(query, StringComparison.OrdinalIgnoreCase))
            .GroupBy(feature => feature.category)
            .OrderBy(category => category.Key.order)
            .Select(category => (category.Key, category.ToArray()))
            .ToArray();
    }

    private void DrawLibrary(Rect area)
    {
        if (categoriesWithChoices.Length == 0)
        {
            TitleWidgets.Note(area, FeatureKeys.NoMatches.Translate());
            return;
        }
        float width = area.width - 18;
        float height = categoriesWithChoices.Sum(group => HeaderHeight + HeaderGap +
            (folded.Contains(group.Category) ? 0 : FeatureWidgets.Height(group.Choices.Length, width)));
        libraryScroll.y = Mathf.Clamp(libraryScroll.y, 0, Math.Max(0, height - area.height));
        Widgets.BeginScrollView(area, ref libraryScroll, new Rect(0, 0, width, height));
        float y = 0;
        foreach (var (category, choices) in categoriesWithChoices)
        {
            bool closed = folded.Contains(category);
            DrawCategoryHeader(category, closed, width, y);

            y += HeaderHeight + HeaderGap;
            if (closed)
                continue;
            DrawGrid(choices, width, y, false);
            y += FeatureWidgets.Height(choices.Length, width);
        }
        Widgets.EndScrollView();
    }

    private void DrawGrid(IReadOnlyList<TitleFeatureDef> choices, float width, float y, bool compact)
    {
        for (int i = 0; i < choices.Count; i++)
        {
            Rect tile = FeatureWidgets.Cell(i, width, y, compact);
            TitleFeatureDef feature = choices[i];
            bool selected = draft.features.Contains(feature);
            string replacement = selected ? null : ReplacementLabel(feature);
            if (FeatureWidgets.FeatureTile(tile, feature, selected, replacement))
                clicked = feature;
            if (selected && hovered != null && hovered != feature && hovered.ConflictsWith(feature))
                Widgets.DrawLightHighlight(tile);
            if (!Mouse.IsOver(tile))
                continue;
            hoveredThisFrame = feature;
            UpdateHint(feature, selected, replacement);
        }
    }

    private void DrawSelection(ref Rect area, bool compact)
    {
        TitleWidgets.Label(new Rect(area.x, area.y, area.width, 22), FeatureKeys.SelectedFeatures.Translate());
        area.yMin += 26;
        
        float height = Mathf.Clamp(FeatureWidgets.Height(draft.features.Count, area.width - 18, compact), 
            min: 23, max: compact ? 64 : 114);
        
        var chosen = new Rect(area.x, area.y, area.width, height);
        if (draft.features.Count == 0)
            TitleWidgets.Note(chosen, FeatureKeys.ChooseFeatures.Translate());
        else
        {
            var view = new Rect(0, 0, chosen.width - 18, FeatureWidgets.Height(draft.features.Count, chosen.width - 18, compact));
            Widgets.BeginScrollView(chosen, ref selectedScroll, view);
            DrawGrid(draft.features, view.width, 0, compact);
            Widgets.EndScrollView();
        }

        area.yMin = chosen.yMax + 6;
    }

    private void DrawSearch(ref Rect area)
    {
        var search = new Rect(area.xMax - 318, area.y, 243, 31);
        TitleWidgets.Label(new Rect(area.x, area.y, area.width - 323, 31), FeatureKeys.AvailableFeatures.Translate());
        string next = Widgets.TextField(search, query ?? "");
        
        if (next.Length == 0)
            TitleWidgets.Label(search.ContractedBy(5), FeatureKeys.SearchFeatures.Translate(), TitleTheme.Muted, GameFont.Tiny);
        
        if (TitleWidgets.Button(new Rect(search.xMax + 6, area.y, 69, 31), FeatureKeys.ClearSearch.Translate()))
            next = "";
        
        if (query != next)
            Filter(next);
        
        area.yMin += 38;
    }

    private void DrawCategoryHeader(TitleFeatureCategoryDef category, bool closed, float width, float y)
    {
        var header = new Rect(0, y, width, HeaderHeight);
        Widgets.DrawHighlightIfMouseover(header);
        GUI.DrawTexture(new Rect(0, y + 3, 18, 18), closed ? TexButton.Reveal : TexButton.Collapse);
        Rect caption = header;
        caption.xMin += 20;
        TitleWidgets.Label(caption, category.LabelCap);
        if (Widgets.ButtonInvisible(header) && !folded.Add(category))
            folded.Remove(category);
    }

    private void UpdateHint(TitleFeatureDef feature, bool selected, string replacement)
    {
        var preview = draft.Copy();
        preview.ToggleFeature(feature);
        int delta = preview.PointBalance - draft.PointBalance;
        string action = selected
            ? FeatureKeys.RemoveFeature.Translate(feature.LabelCap)
            : replacement ?? FeatureKeys.AddFeature.Translate(feature.LabelCap).ToString();

        hint = FeatureKeys.FeatureHint.Translate(action, delta.ToString("+0;-0;0"), feature.description ?? "");
    }
}
