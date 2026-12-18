using TitularRoyalty.UI.Styling;
using UnityEngine;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Windows;

/// <summary>Common modal frame with scaled margins, a single close control and an explicit preview marker.</summary>
internal abstract class TitleWindow : Window
{
    private readonly Vector2 size;
    private Rect dragArea;
    protected bool Compact => windowRect.height < 720;
    protected override float Margin => Compact ? 11 : StandardMargin;
    public override Vector2 InitialSize => new(Math.Min(size.x, Verse.UI.screenWidth * .98f),
        Math.Min(size.y, Verse.UI.screenHeight * .96f));

    protected TitleWindow(float width, float height) : base(TitleWindowDrawing.Instance)
    {
        size = new(width, height);
        absorbInputAroundWindow = grayOutIfOtherDialogOpen = forcePause = true;
        doCloseX = true;
        closeOnAccept = false;
    }

    protected RectDivider Layout(Rect rect) =>
        new(rect, ID, Vector2.one * (Compact ? T.CompactGap : T.Gap));

    /// <summary>Reserves the header and returns the available area between the crest and close button.</summary>
    protected Rect HeaderArea(ref RectDivider layout, bool crest = false)
    {
        Rect row = layout.NewRow(crest ? 56 : 44);
        dragArea = new Rect(0, 0, windowRect.width - 26, Margin + row.height);
        row.xMax -= 8;
        if (crest)
        {
            Widgets.DrawTextureFitted(new Rect(row.x, row.center.y - 23, 46, 46), TitleArt.Crest, 1);
            Widgets.DrawBoxSolid(new Rect(row.x + 57, row.y + 4, 1, row.height - 8), T.Line);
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

    protected static void Caption(Rect rect, string title, string subtitle = null)
    {
        Label(new Rect(rect.x, rect.center.y - 24, rect.width, 29), title, font: GameFont.Medium);
        Label(new Rect(rect.x, rect.center.y + 5, rect.width, 19),
            $"PREVIEW  ·  {subtitle ?? "Simulated changes"}", T.Gold, GameFont.Tiny);
    }

    protected void Header(ref RectDivider layout, string title, string subtitle = null, bool crest = false) =>
        Caption(HeaderArea(ref layout, crest), title, subtitle);

    protected static void Open(Window child) => Find.WindowStack.Add(child);
}
