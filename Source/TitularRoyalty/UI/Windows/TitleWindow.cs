using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Common modal frame with scaled margins and a single close control.</summary>
public abstract class TitleWindow : Window
{
    private readonly Vector2 size;
    private Rect dragArea;
    protected bool Compact => windowRect.height < 720;
    protected override float Margin => Compact ? 11 : StandardMargin;
    public override Vector2 InitialSize =>
        new Vector2(Math.Min(size.x, Verse.UI.screenWidth * .98f), Math.Min(size.y, Verse.UI.screenHeight * .96f));

    protected TitleWindow(float width, float height) : base(TitleWindowDrawing.Instance)
    {
        size = new Vector2(width, height);
        absorbInputAroundWindow = grayOutIfOtherDialogOpen = forcePause = true;
        doCloseX = true;
        closeOnAccept = false;
    }

    protected RectDivider Layout(Rect rect) =>
        new RectDivider(rect, ID, Vector2.one * (Compact ? TitleTheme.CompactGap : TitleTheme.Gap));

    /// <summary>Reserves the header and returns the available area between the crest and close button.</summary>
    protected Rect GetHeaderArea(ref RectDivider layout, Texture2D crest = null, Color? tint = null)
    {
        Rect row = layout.NewRow(crest != null ? 56 : 44);
        dragArea = new Rect(0, 0, windowRect.width - 26, Margin + row.height);
        row.xMax -= 8;
        if (crest != null)
        {
            Color previousColor = GUI.color;
            GUI.color = tint ?? previousColor;
            Widgets.DrawTextureFitted(new Rect(row.x, row.center.y - 23, 46, 46), crest, 1);
            GUI.color = previousColor;
            Widgets.DrawBoxSolid(new Rect(row.x + 57, row.y + 4, 1, row.height - 8), TitleTheme.Line);
            row.xMin += 69;
        }
        return row;
    }

    // Called outside the content group, after buttons have handled their input.
    protected override void LateWindowOnGUI(Rect inRect)
    {
        if (Find.WindowStack.CurrentWindowGetsInput && !ReorderableWidget.Dragging)
            GUI.DragWindow(dragArea);
    }

    protected static void DrawCaption(Rect rect, string title, string subtitle = null)
    {
        TitleWidgets.Label(new Rect(rect.x, rect.center.y - (subtitle == null ? 14 : 24), rect.width, 29), title, font: GameFont.Medium);
        TitleWidgets.Label(new Rect(rect.x, rect.center.y + 5, rect.width, 19),
            subtitle ?? string.Empty, TitleTheme.Gold, GameFont.Tiny);
    }

    protected void DrawHeader(ref RectDivider layout, string title, string subtitle = null, bool crest = false) =>
        DrawCaption(GetHeaderArea(ref layout, crest ? Resources.Crest : null), title, subtitle);

    protected static void OpenWindow(Window child) => Find.WindowStack.Add(child);
}
