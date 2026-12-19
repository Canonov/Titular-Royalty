using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Widget;

/// <summary>Uses the same measurements for scroll bounds and feature tile placement.</summary>
internal static class FeatureWidgets
{
    private const float TileGap = 8;
    private static int Columns(float width, float gap) => Math.Max(1, (int)((width + gap) / (96 + gap)));
    private static float TileHeight(bool compact) => compact ? 56 : 103;

    public static float Height(int count, float width, bool compact = false, float gap = TileGap) =>
        Mathf.CeilToInt((float)count / Columns(width, gap)) * (TileHeight(compact) + gap);

    public static Rect Cell(int index, float width, float y, bool compact = false, float gap = TileGap)
    {
        int columns = Columns(width, gap);
        float pitch = (width + gap) / columns, height = TileHeight(compact);
        return new Rect(index % columns * pitch, y + index / columns * (height + gap), pitch - gap, height);
    }

    public static bool FeatureTile(Rect rect, TitleFeatureDef feature, bool selected, string replacement)
    {
        bool hover = Mouse.IsOver(rect);
        TitleSurfaces.IconTile(rect, selected, hover, feature: true);
        var art = new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 26);
        DrawArtwork(rect, art, feature, selected);

        DrawPoints(rect, art.yMax + 10, feature);

        string tip = $"{feature.LabelCap}\n{feature.description}";
        if (replacement != null)
        {
            Widgets.DrawBoxSolidWithOutline(rect, Color.clear, hover ? TitleTheme.Warning : TitleTheme.DangerEdge);
            TitleWidgets.Label(new Rect(rect.xMax - 17, rect.y + 1, 16, 20), "!", TitleTheme.Warning);
            tip += $"\n\n{replacement.Colorize(TitleTheme.Warning)}";
        }
        TooltipHandler.TipRegion(rect, tip);
        return Widgets.ButtonInvisible(rect);
    }

    public static void DrawPointIcon(float left, float centerY) =>
        GUI.DrawTexture(new Rect(left, centerY - 8, 16, 16), BaseContent.BadTex);

    private static void DrawFeatureName(Rect rect, string name)
    {
        using (new TextBlock(Color.black))
            Widgets.Label(new Rect(rect.x, rect.y + 2, rect.width, rect.height), name);
        Widgets.Label(rect, name);
    }

    private static void DrawArtwork(Rect rect, Rect art, TitleFeatureDef feature, bool selected)
    {
        Widgets.DrawTextureFitted(art, Resources.GetFeatureIcon(feature), 1);
        if (selected)
            TitleWidgets.Label(new Rect(rect.xMax - 18, rect.y, 18, 20), "✓", TitleTheme.Accent);

        using (new TextBlock(GameFont.Small, TextAnchor.LowerCenter, true, Color.white))
        {
            float height = Mathf.Min(art.height, Text.LineHeight * 2);
            var name = new Rect(art.x + 1, art.yMax - height, art.width - 2, height);
            DrawFeatureName(name, feature.LabelCap.ToString().TruncateHeight(name.width, name.height));
        }
    }

    private static void DrawPoints(Rect rect, float centerY, TitleFeatureDef feature)
    {
        using var style = new TextBlock(GameFont.Tiny);
        string points = feature.points.ToString("+0;-0;0");
        float textWidth = Mathf.Ceil(Text.CalcSize(points).x) + 2;
        float left = rect.center.x - (16 + 3 + textWidth) / 2;
        DrawPointIcon(left, centerY);
        TitleWidgets.Label(new Rect(left + 19, centerY - 10, textWidth, 20), points,
            TitleTheme.Muted, GameFont.Tiny, TextAnchor.MiddleCenter);
    }
}
