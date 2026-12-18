using UnityEngine;

namespace TitularRoyalty.UI.Styling;

/// <summary>Uses native window clipping and dimming with the v9 frame.</summary>
internal sealed class TitleWindowDrawing : IWindowDrawing
{
    public static readonly TitleWindowDrawing Instance = new();
    private readonly DefaultWindowDrawing standard = new();
    public GUIStyle EmptyStyle => standard.EmptyStyle;
    public void DoWindowBackground(Rect rect) =>
        Widgets.DrawBoxSolidWithOutline(rect, TitleTheme.Background, TitleTheme.Border);
    public void BeginGroup(Rect rect) => standard.BeginGroup(rect);
    public void EndGroup() => standard.EndGroup();
    public void DoGrayOut(Rect rect)
    {
        // Verse calls this for any other dialog, including the parent of the active window.
        if (!Find.WindowStack.CurrentWindowGetsInput)
            standard.DoGrayOut(rect);
    }
    public bool DoCloseButton(Rect rect, string text) => standard.DoCloseButton(rect, text);
    public bool DoClostButtonSmall(Rect rect) => standard.DoClostButtonSmall(rect);
}
