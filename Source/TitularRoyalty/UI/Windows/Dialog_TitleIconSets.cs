using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

internal sealed class Dialog_TitleIconSets() : TitleWindow(760, 540)
{
    private readonly TitleIconSetDef[] sets = TitleIcons.Categories.Where(s => !s.pickerOnly)
        .OrderByDescending(s => s == TitleIcons.Active).ThenBy(s => s.label).ToArray();
    private readonly TitleTierDef[] tiers = DefDatabase<TitleTierDef>.AllDefs.OrderBy(t => t.tier).ToArray();
    private TitleIconSetDef selected = TitleIcons.Active;
    private Vector2 scroll;

    internal static string SetLabel(TitleIconSetDef set) => set == TitleIcons.Active
        ? "TR_UI.Icons.Active".Translate(set.LabelCap).ToString() : set.LabelCap.ToString();

    public override void DoWindowContents(Rect inRect)
    {
        var layout = Layout(inRect);
        DrawHeader(ref layout, "TR_UI.Icons.Set".Translate());
        var buttons = Layout(layout.NewRow(40, VerticalJustification.Bottom));
        if (TitleWidgets.Button(buttons.NewCol(108), "Cancel".Translate())) Close();
        if (TitleWidgets.Button(buttons.NewCol(128, HorizontalJustification.Right),
            "TR_UI.Icons.Apply".Translate(), enabled: selected != null && selected != TitleIcons.Active))
        {
            Find.PlayerTitles.SetIconSet(selected);
            Close();
        }
        TitleWidgets.Note(layout.NewRow(36, VerticalJustification.Bottom), "TR_UI.Icons.Hint".Translate());
        float width = layout.Rect.width - 18;
        Widgets.BeginScrollView(layout, ref scroll, new Rect(0, 0, width, sets.Length * 140));
        for (int i = 0; i < sets.Length; i++)
        {
            var set = sets[i];
            var row = new Rect(0, i * 140, width, 132);
            TitleSurfaces.IconTile(row, set == selected, Mouse.IsOver(row));
            TitleWidgets.Label(new Rect(12, row.y + 4, width - 24, 26), SetLabel(set));
            float pitch = width / tiers.Length;
            for (int j = 0; j < tiers.Length; j++)
            {
                var tier = tiers[j];
                var cell = new Rect(j * pitch, row.y + 32, pitch, 66);
                Widgets.DrawTextureFitted(cell, set.Default(tier.tier).texture, 1);
                TitleWidgets.Label(new Rect(cell.x, cell.yMax, pitch, 28), tier.LabelCap,
                    font: GameFont.Tiny, align: TextAnchor.MiddleCenter);
            }
            if (Widgets.ButtonInvisible(row)) selected = set;
        }
        Widgets.EndScrollView();
    }
}
