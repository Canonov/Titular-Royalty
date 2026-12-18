using TitularRoyalty.UI.Preview;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Controls;

/// <summary>Shared portrait placeholder and two-line caption for simulated colonists.</summary>
internal static class HolderWidgets
{
    public static void Person(Rect area, PreviewPawn person, string detail)
    {
        var icon = new Rect(area.x, area.center.y - 17, 34, 34);
        Widgets.DrawBoxSolidWithOutline(icon, TitleTheme.Inset, TitleTheme.Line);
        TitleWidgets.Label(icon, person.Name[..1], TitleTheme.Accent, align: TextAnchor.MiddleCenter);
        area.xMin += 43;
        TitleWidgets.Label(new Rect(area.x, area.center.y - 21, area.width, 22), person.Name);
        TitleWidgets.Label(new Rect(area.x, area.center.y + 1, area.width, 20), detail, TitleTheme.Muted, GameFont.Tiny);
    }

    public static void List(Rect area, PreviewPawn[] people, ref Vector2 scroll, Action<Rect, PreviewPawn> actions = null)
    {
        if (people.Length == 0)
        {
            TitleWidgets.Label(area, "No holders.", TitleTheme.Muted, align: TextAnchor.UpperLeft);
            return;
        }
        float width = area.width - 18;
        scroll.y = Mathf.Clamp(scroll.y, 0, Math.Max(0, people.Length * 54 - area.height));
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, people.Length * 54));
        for (int i = 0; i < people.Length; i++)
        {
            PreviewPawn person = people[i];
            var row = new Rect(0, i * 54, width, 53);
            Widgets.DrawHighlightIfMouseover(row);
            Rect caption = row;
            if (actions != null)
            {
                caption.xMax -= 162;
                actions(new Rect(row.xMax - 158, row.y + 10, 158, 33), person);
            }
            Person(caption, person, actions == null ? $"{person.Location}  ·  {person.Held?.label}" : person.Location);
        }
        Widgets.EndScrollView();
    }
}
