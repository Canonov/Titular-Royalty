using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Preview;
using UnityEngine;
using TitularRoyalty.UI.Controls;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Windows;

/// <summary>Staff flow for a known preview target. Duplicate names retain a visible rank identifier.</summary>
internal sealed class Dialog_ChooseTitles(TitlePreviewSession session, PreviewPawn person) : TitleWindow(345, 610)
{
    private readonly string[] labels = Labels(session.Roster, person);
    private Vector2 scroll;

    internal static string[] Labels(List<TitleDesign> roster, PreviewPawn target)
    {
        var forms = roster.Select(target.DisplayName).ToArray();
        var names = forms.Select((form, i) => form != roster[i].label && forms.Count(x => x == form) > 1
            ? $"{form} ({roster[i].label})" : form).ToArray();
        return names.Select((name, i) => names.Count(x => x == name) > 1
            ? $"{name} · {roster[i].Tier.LabelCap} #{i + 1}" : name).ToArray();
    }

    public override void DoWindowContents(Rect inRect)
    {
        var layout = Layout(inRect);
        Header(ref layout, $"Grant to {person.Name}", "Current · " + (person.Held == null ? "Untitled" : person.DisplayName(person.Held)));
        Note(layout.NewRow(44), "TR_UI_Assignment".Translate());
        if (Button(layout.NewRow(34, VerticalJustification.Bottom), "Close".Translate())) Close();
        if (labels.Length == 0)
        {
            Note(layout, "No titles yet. Open Manage titles to create one.");
            return;
        }
        Rect area = layout;
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, labels.Length * 46));
        for (int i = 0; i < labels.Length; i++)
        {
            var title = session.Roster[i];
            bool current = person.Held == title;
            var row = new Rect(0, i * 46, width, 43);
            TitleSurfaces.StaffRow(row, current);
            TooltipHandler.TipRegion(row, labels[i] + "\n" + Simulation);
            TitleRowWidgets.Insignia(new Rect(6, row.y + 5, 32, 32), title);
            Label(new Rect(46, row.y, width - 74, row.height), labels[i], current ? T.Muted : Color.white);
            if (current) Label(new Rect(width - 24, row.y, 24, row.height), "✓", T.Good);
            if (current || !Widgets.ButtonInvisible(row)) continue;
            session.Assign(person, title);
            Close();
            break;
        }
        Widgets.EndScrollView();
    }
}
