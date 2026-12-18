using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Panels;

/// <summary>Scrollable preset details with an import action pinned beneath the feature list.</summary>
internal sealed class PresetDetailsPanel
{
    private Vector2 scroll;
    private TitleDesign previous;

    public bool Draw(Rect area, TitleDesign design, bool full, bool duplicate)
    {
        if (previous != design)
            scroll = Vector2.zero;

        previous = design;

        Widgets.DrawBoxSolid(area, TitleTheme.Panel);
        var layout = new RectDivider(area.ContractedBy(12), 721, Vector2.one * 6);
        Rect import = layout.NewRow(42, VerticalJustification.Bottom);
        TitleWidgets.Note(layout.NewRow(44, VerticalJustification.Bottom), text: full
            ? "Roster full. You need one free slot."
            : duplicate ? "This name already exists. Save adds a separate title." : "Edit a copy before saving. Existing titles stay in place.");

        Rect list = layout;
        float width = list.width - 18;
        float descHeight = string.IsNullOrWhiteSpace(design.description)
            ? 0
            : Text.CalcHeight(design.description, width) + 8;

        float height = 112 + descHeight + Math.Max(1, design.features.Count) * 56;

        Widgets.BeginScrollView(list, ref scroll, new Rect(0, 0, width, height));

        TitleRowWidgets.Identity(new Rect(0, 0, width, 45), design);

        string icon = design.iconName == null
            ? "TR_UI_AutomaticIcon".Translate()
            : "TR_UI_CustomIcon".Translate();

        TitleWidgets.Note(new Rect(0, 46, width, 22), $"{design.Tier.LabelCap}  ·  {icon}");
        if (descHeight > 0)
            Widgets.Label(new Rect(0, 70, width, descHeight), design.description);
        TitleWidgets.Heading(new Rect(0, 72 + descHeight, width, 30), "TR_UI_Starting".Translate());
        float y = 110 + descHeight;
        if (design.features.Count == 0)
            TitleWidgets.Note(new Rect(0, y, width, 26), "TR_UI_NoFeatures".Translate());

        foreach (TitleFeatureDef feature in design.features)
        {
            Widgets.DrawTextureFitted(new Rect(0, y + 7, 38, 38), TitleArt.Feature(feature), 1);
            TitleWidgets.Label(new Rect(45, y + 4, width - 88, 18), feature.category.LabelCap, TitleTheme.Muted, GameFont.Tiny);
            TitleWidgets.Label(new Rect(45, y + 22, width - 88, 24), feature.LabelCap);
            TitleWidgets.Label(new Rect(width - 40, y, 40, 50), $"{feature.points:+0;-0;0}", align: TextAnchor.MiddleRight);
            Widgets.DrawLineHorizontal(0, y + 52, width, TitleTheme.Line);
            TooltipHandler.TipRegion(new Rect(0, y, width, 52), feature.description);
            y += 56;
        }

        Widgets.EndScrollView();
        return TitleWidgets.Button(import, "TR_UI_Import".Translate(), ButtonKind.Primary, !full,
            TitleWidgets.Simulation);
    }
}
