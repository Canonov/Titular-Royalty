using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Panels;
using TitularRoyalty.UI.Preview;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Previews installed presets. Importing one draft and replacing the roster are separate actions.</summary>
internal sealed class Dialog_RealmPresets : TitleWindow
{
    private readonly TitlePreviewSession session;
    private readonly PresetDetailsPanel details = new();
    private Vector2 scroll;
    private TitleDesign[] titles;
    private TitleDesign selected;
    private int tiers;
    private string error;
    public RealmTypeDef Preset { get; private set; }

    public Dialog_RealmPresets(TitlePreviewSession session) : base(790, 770)
    {
        this.session = session;
        Select(DefDatabase<RealmTypeDef>.GetNamed("RealmType_Kingdom"));
    }

    private void Select(RealmTypeDef preset)
    {
        Preset = preset;
        error = null;
        scroll = Vector2.zero;
        titles = preset.titles?.Where(t => t?.Valid == true).OrderBy(t => t.tier).Reverse().ToArray() ?? [];
        if (titles.Length != preset.titles?.Count || titles.Length > TitlePool.Capacity)
            error = "Invalid or oversized preset. Replacement unavailable.";
        selected = titles.FirstOrDefault();
        tiers = titles.Select(t => t.tier).Distinct().Count();
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Header(ref layout, "TR_Presets".Translate(), $"Greyhaven  ·  {session.Roster.Count} of {TitlePool.Capacity} titles", true);
        Rect chooser = layout.NewRow(56);
        DrawChooser(chooser);

        DrawReplacement(layout.NewRow(80, VerticalJustification.Bottom));
        if (selected == null)
        {
            TitleWidgets.Label(layout, "TR_UI_NoTitles".Translate(), TitleTheme.Muted);
            return;
        }
        DrawList(layout.NewCol(layout.Rect.width * .48f, marginOverride: 16));
        if (details.Draw(layout, selected, session.Full, session.Roster.Any(t => t.label == selected.label)))
            Open(new Dialog_TitleEditor(session, source: this, template: selected));
    }

    private void DrawList(Rect area)
    {
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, titles.Length * 49 + tiers * 32));
        float y = 0;
        for (int i = 0; i < titles.Length; i++)
        {
            TitleDesign title = titles[i];
            if (i == 0 || titles[i - 1].tier != title.tier)
            {
                TitleWidgets.Heading(new Rect(0, y, width, 29), title.Tier.LabelCap);
                y += 32;
            }
            DrawTitleRow(title, width, y);

            y += 49;
        }
        Widgets.EndScrollView();
    }

    private void DrawReplacement(Rect area)
    {
        PreviewPawn[] held = session.People.Where(p => p.Held != null).ToArray();
        Widgets.DrawBoxSolid(area, TitleTheme.Panel);
        RectDivider footer = Layout(area.ContractedBy(10));
        Rect button = footer.NewCol(170, HorizontalJustification.Right);
        TitleWidgets.Label(new Rect(footer.Rect.x, footer.Rect.y, footer.Rect.width, 24), $"Entire preset  ·  {titles.Length} titles");
        TitleWidgets.Note(new Rect(footer.Rect.x, footer.Rect.y + 24, footer.Rect.width, 36), error ?? (held.Length > 0
            ? $"{held.Length} assignments must be cleared first."
            : $"Replaces all {session.Roster.Count} current designs. Confirmation required."),
                error == null ? TitleTheme.Muted : TitleTheme.Warning);
        if (!TitleWidgets.Button(button.ContractedBy(0, 10), held.Length > 0 ? "TR_UI_Review".Translate() : "TR_UI_Replace".Translate(),
            ButtonKind.Danger, error == null, TitleWidgets.Simulation)) return;

        ConfirmReplacement(held);
    }

    private void ConfirmReplacement(PreviewPawn[] held)
    {
        if (held.Length > 0)
            Open(new Dialog_TitleConfirmation("TR_UI_ReviewHolders".Translate(),
                "Every title must be unassigned, including caravan members’ titles. " +
                "Revoking all takes effect immediately, even if you cancel replacement.", $"Revoke all ({held.Length})",
                () =>
                {
                    foreach (PreviewPawn person in held)
                        session.Assign(person, null);
                }, held));
        else
            Open(new Dialog_TitleConfirmation($"Replace all {session.Roster.Count} titles?",
                $"{Preset.LabelCap} will load {titles.Length} unassigned titles. All current preview designs and edits will be lost.",
                "Replace roster", () =>
                {
                    if (session.Replace(Preset))
                        Close();
                    else
                        error = "Cannot replace this roster. Check holders and preset validity.";
                }));
    }

    private void DrawChooser(Rect chooser)
    {
        Widgets.DrawBoxSolid(chooser, TitleTheme.Panel);
        RectDivider controls = Layout(chooser.ContractedBy(10));
        TitleWidgets.Label(controls.NewCol(90, HorizontalJustification.Right), $"{tiers} tiers", TitleTheme.Muted,
            align: TextAnchor.MiddleRight);
        if (TitleWidgets.Button(controls, $"{Preset.LabelCap}  ·  {titles.Length} titles    ▾"))
            Open(new FloatMenu(DefDatabase<RealmTypeDef>.AllDefs.Select(p =>
                new FloatMenuOption($"{p.LabelCap}  ·  {p.titles?.Count ?? 0}", () => Select(p))).ToList()));
    }

    private void DrawTitleRow(TitleDesign title, float width, float y)
    {
        var row = new Rect(0, y, width, 47);
        if (selected == title)
            Widgets.DrawBoxSolidWithOutline(row, TitleTheme.Selected, TitleTheme.Accent);
        else
            Widgets.DrawHighlightIfMouseover(row);
        TitleRowWidgets.Identity(new Rect(6, y, width - 42, 47), title);
        var count = new Rect(width - 34, y, 32, 47);
        TitleWidgets.Label(count, title.features.Count.ToString(), TitleTheme.Muted, GameFont.Tiny, TextAnchor.MiddleCenter);
        TooltipHandler.TipRegion(count, "TR_UI_Starting".Translate());
        if (Widgets.ButtonInvisible(row))
            selected = title;
    }
}
