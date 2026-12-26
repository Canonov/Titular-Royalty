using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Panels;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Combines identity and feature editing in a detached draft with a pinned budget and footer.</summary>
internal sealed class Dialog_TitleEditor : TitleWindow
{
    private readonly Dialog_ManageTitles owner;
    private readonly TitleDesign original, draft;
    private readonly TitleFeaturePanel features;
    private readonly bool importing;
    private Vector2 scroll;

    public Dialog_TitleEditor(Dialog_ManageTitles owner, TitleDesign original = null)
        : this(owner, original, original?.Copy() ?? new TitleDesign()) { }

    /// <summary>Imports a detached template as a new design, even if a mod supplied a slot.</summary>
    internal static Dialog_TitleEditor FromPreset(Dialog_ManageTitles owner, TitleDesign template)
    {
        TitleDesign copy = template.Copy();
        copy.slot = 0;
        return new Dialog_TitleEditor(owner, null, copy, importing: true);
    }

    private Dialog_TitleEditor(Dialog_ManageTitles owner, TitleDesign original, TitleDesign draft, bool importing = false) : base(830, 840)
    {
        this.owner = owner;
        this.original = original;
        this.draft = draft;
        this.importing = importing;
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
        bool valid = draft.Valid && (original != null || !owner.Full);
        if (TitleWidgets.Button(actions.NewCol(126, HorizontalJustification.Right),
            EditorKeys.SaveTitle.Translate(), enabled: valid))
        {
            if ((original == null || Find.PlayerTitles.Designs.Contains(original)) && Find.PlayerTitles.Save(draft))
            {
                owner.Refresh(draft);
                Close();
            }
            else
                Messages.Message(EditorKeys.SaveFailed.Translate(), MessageTypeDefOf.RejectInput);
        }

        string reason = string.IsNullOrWhiteSpace(draft.label) ? EditorKeys.NameRequired.Translate() :
            !valid ? EditorKeys.InvalidDraft.Translate() :
            original == null || draft.tier != original.tier ? EditorKeys.TopOfTier.Translate(draft.TierLabel) : "";
        TitleWidgets.Note(actions, reason, valid ? TitleTheme.Muted : TitleTheme.Warning);
    }

    private void DrawHeader(ref RectDivider layout)
    {
        string title = original != null ? EditorKeys.EditTitle.Translate(original.label)
            : importing ? PresetKeys.ImportDraft.Translate() : ManagerKeys.NewTitle.Translate();
        int holders = original == null ? 0 : owner.GetDesignHolders(original).Length;
        string subtitle = holders == 0 ? EditorKeys.UnsavedDraft.Translate() : EditorKeys.AffectedHolders.Translate(holders);
        DrawHeader(ref layout, title, subtitle);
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
            OpenWindow(new Dialog_TitleIcons(draft));
        features.Draw(fields, Compact);
        if (overflow)
            Widgets.EndScrollView();
    }
}
