using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Widget;

/// <summary>Common visual identity used by roster rows, preset details and editor drafts.</summary>
internal static class TitleRowWidgets
{
    public static Texture2D Icon(TitleDesign design, TitleIconSetDef set = null) =>
        TitleIcons.Get(design.iconName, design.AutomaticRank, design.tier, set);

    /// <summary>Draws the dragged title above the scroll view in screen coordinates.</summary>
    public static void DragPreview(TitleDesign title)
    {
        var position = GenUI.GetMouseAttachedWindowPos(210, 52);
        var bounds = new Rect(position.x, position.y, 210, 52);
        Find.WindowStack.ImmediateWindow(173461920, bounds, WindowLayer.Super, () =>
        {
            Widgets.DrawBoxSolidWithOutline(bounds.AtZero(), TitleTheme.Background, TitleTheme.Accent);
            Identity(bounds.AtZero().ContractedBy(6), title);
        }, doBackground: false, shadowAlpha: 0);
    }

    public static void Insignia(Rect badge, TitleDesign design, TitleIconSetDef set = null)
    {
        Widgets.DrawBoxSolidWithOutline(badge, TitleTheme.Inset, TitleTheme.Line);
        Widgets.DrawTextureFitted(badge.ContractedBy(3), Icon(design, set), 1);
    }

    public static void Identity(Rect rect, TitleDesign design, TitleIconSetDef set = null)
    {
        var badge = new Rect(rect.x, rect.center.y - TitleTheme.Icon / 2, TitleTheme.Icon, TitleTheme.Icon);
        Insignia(badge, design, set);
        rect.xMin += TitleTheme.Icon + TitleTheme.Gap;
        if (string.IsNullOrWhiteSpace(design.labelFemale) || design.label == design.labelFemale)
            TitleWidgets.Label(rect, design.label);
        else
        {
            TitleWidgets.Label(new Rect(rect.x, rect.center.y - 21, rect.width, 22), design.label);
            TitleWidgets.Label(new Rect(rect.x, rect.center.y, rect.width, 21), design.labelFemale, TitleTheme.Muted);
        }
        if (!ReorderableWidget.Dragging && !string.IsNullOrWhiteSpace(design.description))
            TooltipHandler.TipRegion(rect, design.description);
    }

    public static bool DeleteButton(Rect rect, string name)
    {
        bool hover = !ReorderableWidget.Dragging && Mouse.IsOver(rect);
        if (hover)
            Widgets.DrawBoxSolidWithOutline(rect, TitleTheme.Danger, TitleTheme.DangerEdge);
        Vector2 origin = rect.center - Vector2.one * 8.5f;
        Stroke(1, 4, 16, 4);
        Stroke(6, 4, 6, 1);
        Stroke(6, 1, 11, 1);
        Stroke(11, 1, 11, 4);
        Stroke(3, 4, 4, 16);
        Stroke(4, 16, 13, 16);
        Stroke(13, 16, 14, 4);
        Stroke(7, 7, 7, 13);
        Stroke(10, 7, 10, 13);
        if (hover)
            TooltipHandler.TipRegion(rect, ManagerKeys.ConfirmDelete.Translate(name));
        return Widgets.ButtonInvisible(rect);

        void Stroke(float x1, float y1, float x2, float y2) =>
            Widgets.DrawLine(origin + new Vector2(x1, y1), origin + new Vector2(x2, y2),
                hover ? TitleTheme.Warning : TitleTheme.Muted, 1.5f);
    }
}
