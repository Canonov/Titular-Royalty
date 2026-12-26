using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Staff flow for a targeted pawn. Duplicate names retain a visible rank identifier.</summary>
internal sealed class Dialog_ChooseTitles : TitleWindow
{
    private readonly Pawn person;
    private readonly TitleDesign[] roster;
    private readonly string[] labels;
    private Vector2 scroll;

    public Dialog_ChooseTitles(Pawn person) : base(345, 610)
    {
        this.person = person;
        roster = Find.PlayerTitles.Designs.Reverse().ToArray();
        labels = Labels();
    }

    private string[] Labels()
    {
        string[] forms = roster.Select(design => design.Title.GetLabelFor(person)).ToArray();
        string[] names = forms.Select((form, i) => form != roster[i].label && forms.Count(x => x == form) > 1
            ? $"{form} ({roster[i].label})" : form).ToArray();
        return names.Select((name, i) => names.Count(x => x == name) > 1
            ? $"{name} · {roster[i].TierLabel} #{i + 1}" : name).ToArray();
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        int currentIndex = person.GetPlayerTitle(evenIfInactive: true) is { } held ? Array.FindIndex(roster, design => design.Title == held) : -1;
        string currentTitle = currentIndex >= 0 ? labels[currentIndex] : StaffKeys.Untitled.Translate();
        DrawHeader(ref layout, StaffKeys.GrantTo.Translate(person.LabelShortCap), StaffKeys.CurrentTitle.Translate(currentTitle));
        TitleWidgets.Note(layout.NewRow(44), StaffKeys.AssignmentHint.Translate());
        if (TitleWidgets.Button(layout.NewRow(34, VerticalJustification.Bottom), "Close".Translate()))
            Close();
        if (labels.Length == 0)
        {
            TitleWidgets.Note(layout, CommonKeys.EmptyRoster.Translate());
            return;
        }
        Rect area = layout;
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, labels.Length * 46));
        for (int i = 0; i < labels.Length; i++)
        {
            TitleDesign title = roster[i];
            bool current = i == currentIndex;
            var row = new Rect(0, i * 46, width, 43);
            TitleSurfaces.StaffRow(row, current);
            TooltipHandler.TipRegion(row, labels[i]);
            TitleRowWidgets.Insignia(new Rect(6, row.y + 5, 32, 32), title);
            TitleWidgets.Label(new Rect(46, row.y, width - 74, row.height), labels[i], current ? TitleTheme.Muted : Color.white);
            if (current)
                TitleWidgets.Label(new Rect(width - 24, row.y, 24, row.height), "✓", TitleTheme.Good);
            if (current || !Widgets.ButtonInvisible(row))
                continue;
            if (Find.PlayerTitles.Designs.Contains(title))
                person.GrantPlayerTitle(title.Title);
            Close();
            break;
        }
        Widgets.EndScrollView();
    }
}
