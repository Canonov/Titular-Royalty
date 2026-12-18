using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Controls;

internal enum ButtonKind { Normal, Primary, Danger, Bare }

/// <summary>Stateless controls. Callers own actions, scroll positions and draft state.</summary>
internal static class TitleWidgets
{
    public static string Simulation => "TR_UI_Simulation".Translate();

    public static void Label(Rect rect, string text, Color? color = null, GameFont font = GameFont.Small,
        TextAnchor align = TextAnchor.MiddleLeft, bool wrap = false)
    {
        using var style = new TextBlock(font, align, wrap, color ?? Color.white);
        if (wrap)
            Widgets.Label(rect, text);
        else
        {
            string display = text.Truncate(Math.Max(1, rect.width - 2));
            Widgets.Label(rect, display);
            if (display != text && !ReorderableWidget.Dragging)
                TooltipHandler.TipRegion(rect, text);
        }
    }

    public static void Note(Rect rect, string text, Color? color = null) =>
        Label(rect, text, color ?? TitleTheme.Muted, GameFont.Tiny, wrap: true);

    public static bool Button(Rect rect, string text, ButtonKind kind = ButtonKind.Normal,
        bool enabled = true, string tip = null)
    {
        bool hover = enabled && !ReorderableWidget.Dragging && Mouse.IsOver(rect);
        TitleSurfaces.Button(rect, kind, enabled, hover);
        Label(rect.ContractedBy(3), text, enabled ? Color.white : TitleTheme.Muted, align: TextAnchor.MiddleCenter);
        if (tip != null && !ReorderableWidget.Dragging)
            TooltipHandler.TipRegion(rect, tip);
        return enabled && Widgets.ButtonInvisible(rect);
    }

    public static bool IconButton(Rect rect, Texture2D texture, string tip)
    {
        bool hover = !ReorderableWidget.Dragging && Mouse.IsOver(rect);
        TitleSurfaces.Button(rect, ButtonKind.Normal, true, hover);
        Widgets.DrawTextureFitted(rect.ContractedBy(3), texture, 1);
        if (!ReorderableWidget.Dragging)
            TooltipHandler.TipRegion(rect, tip);
        return Widgets.ButtonInvisible(rect);
    }

    public static void Heading(Rect rect, string title)
    {
        Label(rect, title);
        Widgets.DrawLineHorizontal(rect.x, rect.yMax - 1, rect.width, TitleTheme.Border);
    }

    public static string Field(Rect rect, string caption, string value, string placeholder)
    {
        Label(new Rect(rect.x, rect.y, rect.width, 19), caption, TitleTheme.Muted, GameFont.Tiny);
        rect.yMin += 20;
        string result = Widgets.TextField(rect, value ?? "");
        if (result.Length == 0)
            Label(rect.ContractedBy(4), placeholder, TitleTheme.Muted, GameFont.Tiny);
        return result;
    }
}
