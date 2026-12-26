using RimWorld.Planet;
using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Widget;

/// <summary>Pawn portraits and locations shared by holder lists and confirmations.</summary>
internal static class HolderWidgets
{
    public static string Location(Pawn pawn)
    {
        if (pawn.Dead)
            return HolderKeys.Dead.Translate();
        return pawn.MapHeld?.Parent?.LabelCap ?? pawn.GetCaravan()?.LabelCap ?? HolderKeys.OffMap.Translate();
    }

    private static void Person(Rect area, Pawn person, string detail)
    {
        var icon = new Rect(area.x, area.center.y - 17, 34, 34);
        Widgets.DrawBoxSolidWithOutline(icon, TitleTheme.Inset, TitleTheme.Line);
        Widgets.ThingIcon(icon, person);
        area.xMin += 43;
        TitleWidgets.Label(new Rect(area.x, area.center.y - 21, area.width, 22), person.LabelShortCap);
        TitleWidgets.Label(new Rect(area.x, area.center.y + 1, area.width, 20), detail, TitleTheme.Muted, GameFont.Tiny);
    }

    public static void List(Rect area, Pawn[] people, ref Vector2 scroll, Action<Rect, Pawn> actions = null)
    {
        if (people.Length == 0)
        {
            TitleWidgets.Label(area, CommonKeys.NoHolders.Translate(), TitleTheme.Muted, align: TextAnchor.UpperLeft);
            return;
        }
        float width = area.width - 18;
        scroll.y = Mathf.Clamp(scroll.y, 0, Math.Max(0, people.Length * 54 - area.height));
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, people.Length * 54));
        for (int i = 0; i < people.Length; i++)
        {
            Pawn person = people[i];
            var row = new Rect(0, i * 54, width, 53);
            Widgets.DrawHighlightIfMouseover(row);
            Rect caption = row;
            if (actions != null)
            {
                caption.xMax -= 162;
                actions(new Rect(row.xMax - 158, row.y + 10, 158, 33), person);
            }
            string detail = Location(person);
            if (actions == null && person.GetPlayerTitle(evenIfInactive: true) is { } title)
                detail = $"{title.GetLabelFor(person)}  ·  {detail}";
            Person(caption, person, detail);
        }
        Widgets.EndScrollView();
    }
}
