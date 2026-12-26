using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Panels;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Previews installed presets. Importing one draft and replacing the roster are separate actions.</summary>
internal sealed class Dialog_RealmPresets : TitleWindow
{
    private readonly Dialog_ManageTitles owner;
    private readonly TitleManager manager = Find.PlayerTitles;
    private readonly PresetDetailsPanel details = new();
    private Vector2 scroll;
    private TitleDesign[] titles;
    private TitleDesign selected;
    private int tiers;
    private bool canReplace;
    private RealmTypeDef preset;

    public Dialog_RealmPresets(Dialog_ManageTitles owner) : base(790, 770)
    {
        this.owner = owner;
        RealmTypeDef initial = DefDatabase<RealmTypeDef>.GetNamedSilentFail("RealmType_Kingdom")
            ?? DefDatabase<RealmTypeDef>.AllDefs.FirstOrDefault();
        if (initial != null)
            Select(initial);
    }

    private void Select(RealmTypeDef preset)
    {
        this.preset = preset;
        canReplace = TitleManager.CanReplace(preset);
        scroll = Vector2.zero;
        titles = preset.titles?
            .Where(title => title?.Valid == true)
            .OrderBy(title => title.tier)
            .Reverse()
            .ToArray() ?? [];
        selected = titles.FirstOrDefault();
        tiers = titles.Select(t => t.tier).Distinct().Count();
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        DrawHeader(ref layout, PresetKeys.RealmPresets.Translate(),
            PresetKeys.RosterSummary.Translate(Faction.OfPlayer.Name, manager.Designs.Count, TitlePool.Capacity), true);
        if (preset == null)
        {
            TitleWidgets.Note(layout, PresetKeys.NoPresets.Translate());
            return;
        }

        Rect chooser = layout.NewRow(56);
        DrawChooser(chooser);

        DrawReplacement(layout.NewRow(80, VerticalJustification.Bottom));
        if (selected == null)
        {
            TitleWidgets.Label(layout, PresetKeys.NoTitles.Translate(), TitleTheme.Muted);
            return;
        }
        DrawList(layout.NewCol(layout.Rect.width * .48f, marginOverride: 16));
        bool duplicate = manager.Designs.Any(title =>
            string.Equals(title.label, selected.label, StringComparison.OrdinalIgnoreCase));
        if (details.Draw(layout, selected, preset.PreviewSet, owner.Full, duplicate))
        {
            OpenWindow(Dialog_TitleEditor.FromPreset(owner, selected));
            Messages.Message(PresetKeys.EditingCopy.Translate(selected.label), MessageTypeDefOf.NeutralEvent);
        }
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
                TitleWidgets.Heading(new Rect(0, y, width, 29), title.TierLabel);
                y += 32;
            }
            DrawTitleRow(title, width, y);

            y += 49;
        }
        Widgets.EndScrollView();
    }

    private void DrawReplacement(Rect area)
    {
        int count = owner.HolderCount;
        Widgets.DrawBoxSolid(area, TitleTheme.Panel);
        RectDivider footer = Layout(area.ContractedBy(10));
        Rect button = footer.NewCol(170, HorizontalJustification.Right);
        TitleWidgets.Label(footer.NewRow(24), PresetKeys.EntirePreset.Translate(titles.Length));

        string hint = !canReplace ? PresetKeys.InvalidPreset.Translate()
            : count > 0 ? PresetKeys.AffectedHolders.Translate(count)
            : PresetKeys.ReplaceHint.Translate(manager.Designs.Count);
        TitleWidgets.Note(footer, hint, canReplace ? TitleTheme.Muted : TitleTheme.Warning);

        string action = count > 0 ? PresetKeys.ReviewAssignments.Translate() : PresetKeys.ReplaceRoster.Translate();
        if (TitleWidgets.Button(button.ContractedBy(0, 10), action, ButtonKind.Danger, enabled: canReplace))
            ConfirmReplacement();
    }

    /// <summary>Snapshot assignments only when review opens. Closing the confirmation changes nothing.</summary>
    private void ConfirmReplacement()
    {
        RealmTypeDef replacement = preset;
        var reviewed = TitleUtility.GetAllPlayerTitleHolders().Distinct().ToDictionary(pawn => pawn, pawn => pawn.GetPlayerTitle(evenIfInactive: true));
        bool revoke = reviewed.Count > 0;
        string message = PresetKeys.ReplaceWarning.Translate(manager.Designs.Count, replacement.LabelCap, titles.Length);
        if (revoke)
            message = PresetKeys.RevokeWarning.Translate(reviewed.Count) + "\n" + message;

        OpenWindow(new Dialog_TitleConfirmation(PresetKeys.ConfirmReplace.Translate(replacement.LabelCap),
            message, revoke ? PresetKeys.RevokeAndReplace.Translate() : PresetKeys.ConfirmAction.Translate(),
            () =>
            {
                bool replaced = revoke ? manager.ReplaceAndRevoke(replacement, reviewed) : manager.Replace(replacement);
                owner.Refresh();
                if (replaced)
                    Close();
            }, revoke ? reviewed.Keys.ToArray() : null));
    }

    private void DrawChooser(Rect chooser)
    {
        Widgets.DrawBoxSolid(chooser, TitleTheme.Panel);
        RectDivider controls = Layout(chooser.ContractedBy(10));
        TitleWidgets.Label(controls.NewCol(90, HorizontalJustification.Right), PresetKeys.TierCount.Translate(tiers), TitleTheme.Muted,
            align: TextAnchor.MiddleRight);
        if (TitleWidgets.Button(controls, PresetKeys.PresetSummary.Translate(preset.LabelCap, titles.Length) + "    ▾"))
            OpenWindow(new FloatMenu(DefDatabase<RealmTypeDef>.AllDefs.Select(p =>
                new FloatMenuOption(PresetKeys.PresetSummary.Translate(p.LabelCap, p.titles?.Count ?? 0), () => Select(p))).ToList()));
    }

    private void DrawTitleRow(TitleDesign title, float width, float y)
    {
        var row = new Rect(0, y, width, 47);
        if (selected == title)
            Widgets.DrawBoxSolidWithOutline(row, TitleTheme.Selected, TitleTheme.Accent);
        else
            Widgets.DrawHighlightIfMouseover(row);
        TitleRowWidgets.Identity(new Rect(6, y, width - 42, 47), title, preset.PreviewSet);
        var count = new Rect(width - 34, y, 32, 47);
        TitleWidgets.Label(count, title.features.Count.ToString(), TitleTheme.Muted, GameFont.Tiny, TextAnchor.MiddleCenter);
        TooltipHandler.TipRegion(count, PresetKeys.StartingFeatures.Translate());
        if (Widgets.ButtonInvisible(row))
            selected = title;
    }
}
