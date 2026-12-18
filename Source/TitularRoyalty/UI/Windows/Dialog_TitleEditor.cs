using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Panels;
using TitularRoyalty.UI.Preview;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Combines identity and feature editing in a detached draft with a pinned budget and footer.</summary>
internal sealed class Dialog_TitleEditor : TitleWindow
{
    private readonly TitlePreviewSession session;
    private readonly TitleDesign original, draft;
    private readonly TitleFeaturePanel features;
    private readonly Dialog_RealmPresets source;
    private Vector2 scroll;

    public Dialog_TitleEditor(TitlePreviewSession session, TitleDesign original = null,
        Dialog_RealmPresets source = null, TitleDesign template = null) : base(830, 840)
    {
        this.session = session;
        this.original = original;
        this.source = source;
        draft = (original ?? template)?.Copy() ?? new();
        features = new(draft);
    }

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        DrawHeader(ref layout);

        Rect footer = layout.NewRow(36, VerticalJustification.Bottom);
        Rect budget = layout.NewRow(58, VerticalJustification.Bottom);
        Rect body = layout;
        DrawBody(body);

        TitleBudgetPanel.Draw(budget, draft);
        DrawFooter(footer);
    }

    private void DrawFooter(Rect footer)
    {
        RectDivider actions = Layout(footer);
        if (TitleWidgets.Button(actions.NewCol(96), "Cancel".Translate()))
            Close();
        bool valid = draft.Valid && (original != null || !session.Full);
        if (TitleWidgets.Button(actions.NewCol(126, HorizontalJustification.Right),
            "TR_UI_Save".Translate(), enabled: valid, tip: TitleWidgets.Simulation)
            && session.Save(original, draft))
        {
            Close();
            source?.Close();
        }
        string reason = string.IsNullOrWhiteSpace(draft.label) ? "TR_UI_NameRequired".Translate() :
            original == null || draft.tier != original.tier ? $"Moves to the top of {draft.Tier.LabelCap}." : "";
        TitleWidgets.Note(actions, reason, valid ? TitleTheme.Muted : TitleTheme.Warning);
    }

    private void DrawHeader(ref RectDivider layout)
    {
        string title = original != null ? $"Edit {original.label}"
            : source == null ? "TR_New".Translate() : $"Import from {source.Preset.LabelCap}";
        int holders = original == null ? 0 : session.Holders(original).Count();
        string subtitle = holders switch
        {
            0 => "TR_UI_Draft".Translate(),
            1 => "Saving affects 1 holder  ·  Unsaved draft",
            _ => $"Saving affects {holders} holders  ·  Unsaved draft"
        };
        Header(ref layout, title, subtitle);
    }

    private void DrawBody(Rect body)
    {
        bool overflow = body.height < 400;
        if (overflow)
        {
            var view = new Rect(0, 0, body.width - 18, 400);
            Widgets.BeginScrollView(body, ref scroll, view);
            body = view;
        }
        RectDivider fields = Layout(body);
        if (TitleIdentityPanel.Draw(fields.NewRow(110), draft))
            Open(new Dialog_TitleIcons(draft));
        features.Draw(fields, Compact);
        if (overflow)
            Widgets.EndScrollView();
    }
}
