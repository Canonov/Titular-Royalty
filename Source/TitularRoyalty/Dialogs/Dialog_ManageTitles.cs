using UnityEngine;

namespace TitularRoyalty;

/// <summary>Manages the current roster, realm presets and pawn assignments.</summary>
public sealed class Dialog_ManageTitles : Window
{
    private Vector2 scroll;
    private TitleManager Manager => Find.PlayerTitles;
    public override Vector2 InitialSize => new(475, 720);

    public Dialog_ManageTitles()
    {
        doCloseX = forcePause = true;
    }

    /// <summary>Lists titles from highest to lowest with movement restricted to the same tier.</summary>
    public override void DoWindowContents(Rect rect)
    {
        Widgets.Label(new Rect(0, 0, 380, 30), $"{"TR_Command_managetitles_label".Translate()}   {Manager.Designs.Count} / {TitlePool.Capacity}");
        if (Manager.Designs.Count < TitlePool.Capacity && Widgets.ButtonText(new Rect(0, 34, 140, 32), "TR_New".Translate()))
            Find.WindowStack.Add(new Dialog_TitleEditor(new()));
        if (Widgets.ButtonText(new Rect(145, 34, 140, 32), "TR_Presets".Translate()))
            Find.WindowStack.Add(new FloatMenu(DefDatabase<RealmTypeDef>.AllDefs.Select(p =>
                new FloatMenuOption(p.LabelCap, () => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                    "TR_Replace".Translate(p.LabelCap), () => Manager.Replace(p), destructive: true)))).ToList()));
        if (Widgets.ButtonText(new Rect(290, 34, 145, 32), "TR_Revoke".Translate()))
            Revoke();

        var rows = Manager.Designs.ToArray();
        var groups = rows.GroupBy(d => d.tier).Reverse().ToArray();
        Widgets.BeginScrollView(new Rect(0, 76, rect.width, rect.height - 76), ref scroll,
            new Rect(0, 0, rect.width - 18, rows.Length * 40 + groups.Length * 30));
        float y = 0;
        foreach (var group in groups)
        {
            Widgets.Label(new Rect(0, y, 400, 28), group.First().Tier.LabelCap);
            y += 30;
            foreach (var d in group.Reverse())
            {
                DrawRow(d, y);
                y += 40;
            }
        }
        Widgets.EndScrollView();
    }

    /// <summary>Lists all holders, including off-map pawns, for explicit revocation.</summary>
    private void Revoke()
    {
        var options = TitleUtility.GetHolders()
            .Select(p => new FloatMenuOption($"{p.LabelShort} ({p.PlayerTitle.label})",
                () => p.RevokeTitle())).ToList();
        if (options.Count > 0) Find.WindowStack.Add(new FloatMenu(options));
        else Messages.Message("TR_NoHolders".Translate(), MessageTypeDefOf.RejectInput);
    }

    /// <summary>Offers management actions through visible buttons and a context menu.</summary>
    private void DrawRow(TitleDesign d, float y)
    {
        void Edit() => Find.WindowStack.Add(new Dialog_TitleEditor(d));
        void Delete() => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
            "TR_DeleteConfirm".Translate(d.label), () => Manager.Delete(d), destructive: true));
        void Grant()
        {
            Close();
            Find.Targeter.BeginTargeting(TargetingParameters.ForColonist(), target => target.Pawn?.GrantTitle(d.Title));
        }
        var row = new Rect(0, y, 424, 36);
        Widgets.DrawHighlightIfMouseover(row);
        if (Mouse.IsOver(row) && Event.current.type == EventType.MouseDown && Event.current.button == 1)
        {
            Event.current.Use();
            Find.WindowStack.Add(new FloatMenu([
                new("TR_Edit".Translate(), Edit), new("TR_Grant".Translate(), Grant), new("TR_Delete".Translate(), Delete)
            ]));
        }
        Widgets.DrawTextureFitted(new Rect(0, y, 32, 32), Resources.GetTitleIcon(d.Title), 1);
        Widgets.Label(new Rect(36, y + 5, 144, 28), d.label.Truncate(142));
        TooltipHandler.TipRegion(row, d.label + "\n" + d.description);
        if (Manager.CanMove(d, 1) && Widgets.ButtonText(new Rect(180, y, 30, 32), "↑")) Manager.Move(d, 1);
        if (Manager.CanMove(d, -1) && Widgets.ButtonText(new Rect(212, y, 30, 32), "↓")) Manager.Move(d, -1);
        if (Widgets.ButtonText(new Rect(244, y, 52, 32), "TR_Edit".Translate())) Edit();
        if (Widgets.ButtonText(new Rect(298, y, 60, 32), "TR_Grant".Translate())) Grant();
        if (Widgets.ButtonText(new Rect(360, y, 64, 32), "TR_Delete".Translate())) Delete();
    }
}
