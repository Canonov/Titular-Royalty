using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Preview;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Staff flow for a known preview target. Duplicate names retain a visible rank identifier.</summary>
internal sealed class Dialog_ChooseTitles(TitlePreviewSession session, PreviewPawn person) : TitleWindow(345, 610)
{
    private readonly string[] labels = Labels(session.Roster, person);
    private Vector2 scroll;

    internal static string[] Labels(List<TitleDesign> roster, PreviewPawn target)
    {
        string[] forms = roster.Select(target.DisplayName).ToArray();
        string[] names = forms.Select((form, i) => form != roster[i].label && forms.Count(x => x == form) > 1
            ? $"{form} ({roster[i].label})" : form).ToArray();
        return names.Select((name, i) => names.Count(x => x == name) > 1
            ? $"{name} · {roster[i].Tier.LabelCap} #{i + 1}" : name).ToArray();
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Header(ref layout, $"Grant to {person.Name}", "Current · " + (person.Held == null ? "Untitled" : person.DisplayName(person.Held)));
        TitleWidgets.Note(layout.NewRow(44), "TR_UI_Assignment".Translate());
        if (TitleWidgets.Button(layout.NewRow(34, VerticalJustification.Bottom), "Close".Translate()))
            Close();
        if (labels.Length == 0)
        {
            TitleWidgets.Note(layout, "No titles yet. Open Manage titles to create one.");
            return;
        }
        Rect area = layout;
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, labels.Length * 46));
        for (int i = 0; i < labels.Length; i++)
        {
            TitleDesign title = session.Roster[i];
            bool current = person.Held == title;
            var row = new Rect(0, i * 46, width, 43);
            TitleSurfaces.StaffRow(row, current);
            TooltipHandler.TipRegion(row, labels[i] + "\n" + TitleWidgets.Simulation);
            TitleRowWidgets.Insignia(new Rect(6, row.y + 5, 32, 32), title);
            TitleWidgets.Label(new Rect(46, row.y, width - 74, row.height), labels[i], current ? TitleTheme.Muted : Color.white);
            if (current)
                TitleWidgets.Label(new Rect(width - 24, row.y, 24, row.height), "✓", TitleTheme.Good);
            if (current || !Widgets.ButtonInvisible(row))
                continue;
            session.Assign(person, title);
            Close();
            break;
        }
        Widgets.EndScrollView();
    }
}
