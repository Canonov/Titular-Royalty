using TitularRoyalty.UI.Controls;
using UnityEngine;

namespace TitularRoyalty.UI.Styling;

/// <summary>Draws preview backgrounds only. Widgets own input and layout.</summary>
internal static class TitleSurfaces
{
    private static readonly Texture2D fade = CreateFade();

    private static Texture2D CreateFade()
    {
        var texture = new Texture2D(1, 32) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < 32; y++)
            texture.SetPixel(0, y, new Color(0, 0, 0, .34f * (1 - y / 31f)));
        texture.Apply();
        return texture;
    }

    public static void Button(Rect rect, ButtonKind kind, bool enabled, bool hover)
    {
        if (kind == ButtonKind.Bare)
        {
            if (hover)
                Widgets.DrawHighlight(rect);
            return;
        }
        if (!enabled)
        {
            Widgets.DrawBoxSolidWithOutline(rect, TitleTheme.Panel, TitleTheme.Line);
            return;
        }

        Color tint = kind switch
        {
            ButtonKind.Primary => new Color(.78f, .91f, 1f),
            ButtonKind.Danger => new Color(1f, .52f, .57f),
            _ => Color.white
        };
        using (new TextBlock(tint))
        {
            if (hover)
                Widgets.DrawButtonGraphic(rect);
            else
                Widgets.DrawAtlas(rect, Widgets.ButtonBGAtlas);
        }
    }

    /// <summary>Keep staff choices and the current title on the same flat list surface.</summary>
    public static void StaffRow(Rect rect, bool current)
    {
        bool hover = !current && Mouse.IsOver(rect);
        Widgets.DrawBoxSolidWithOutline(rect, hover ? TitleTheme.Button : TitleTheme.Tile, current ? TitleTheme.Accent : TitleTheme.Border);
    }

    public static void IconTile(Rect rect, bool selected, bool hover, bool feature = false)
    {
        if (feature)
        {
            Widgets.DrawBoxSolidWithOutline(rect, selected ? TitleTheme.Selected : TitleTheme.Tile,
                TitleTheme.FeatureBorder, 2);
            GUI.DrawTexture(rect.ContractedBy(2), fade);
        }
        else
        {
            Widgets.DrawBoxSolidWithOutline(rect, selected ? TitleTheme.Selected : TitleTheme.Tile, TitleTheme.Line);
        }
        if (hover || selected)
            Widgets.DrawBoxSolidWithOutline(rect, Color.clear, hover ? Color.white : TitleTheme.Accent, 2);
    }

    public static void BudgetPanel(Rect rect)
    {
        Widgets.DrawBoxSolid(rect, TitleTheme.Panel);
        Widgets.DrawLineHorizontal(rect.x, rect.y, rect.width, TitleTheme.Accent);
    }
}
