using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

internal sealed class Dialog_TitleIcons : TitleWindow
{
    private readonly TitleDesign draft;
    private readonly TitleIconSetDef[] categories;
    private TitleIconSetDef selected;
    private Vector2 sidebarScroll, gridScroll;

    public Dialog_TitleIcons(TitleDesign draft) : base(820, 620)
    {
        this.draft = draft;
        categories = TitleIcons.Categories.OrderBy(s => s == TitleIcons.Active ? 0 : s.pickerOnly ? 2 : 1)
            .ThenBy(s => s.label).ToArray();
        var current = TitleIcons.Get(draft.iconName, draft.AutomaticRank, draft.tier);
        selected = categories.FirstOrDefault(s => s.icons.Any(i => i.texture == current))
            ?? categories.FirstOrDefault();
    }

    public override void DoWindowContents(Rect inRect)
    {
        var layout = Layout(inRect);
        DrawHeader(ref layout, EditorKeys.SelectIcon.Translate());
        TitleWidgets.Heading(layout.NewRow(28), EditorKeys.AutomaticIcon.Translate());
        var actions = Layout(layout.NewRow(38));
        if (draft.iconRank != null)
        {
            string rank = TitleIcons.Active?.Lookup(draft.iconRank)?.Label
                ?? TitleIconSetDefOf.TR_Realms?.Lookup(draft.iconRank)?.Label ?? draft.iconRank;
            if (TitleWidgets.Button(actions.NewCol(actions.Rect.width * .49f),
                "TR_UI.Icons.Rank".Translate(rank), enabled: draft.iconName != null || draft.followTier))
                ChooseAutomatic(false);
        }
        if (TitleWidgets.Button(actions, EditorKeys.FollowTier.Translate(draft.TierLabel),
            enabled: draft.iconName != null || draft.AutomaticRank != null))
            ChooseAutomatic(true);

        if (selected == null) return;
        var sidebar = Layout(layout.NewCol(Math.Min(196, layout.Rect.width * .3f)));
        TitleWidgets.Heading(sidebar.NewRow(28), "TR_UI.Icons.Categories".Translate());
        DrawCategories(sidebar);
        TitleWidgets.Heading(layout.NewRow(28), selected.LabelCap);
        DrawIcons(layout);
    }

    private void ChooseAutomatic(bool followTier)
    {
        draft.iconName = null;
        draft.followTier = followTier;
        Close();
    }

    private void DrawCategories(Rect area)
    {
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref sidebarScroll, new Rect(0, 0, width, categories.Length * 44));
        for (int i = 0; i < categories.Length; i++)
        {
            var set = categories[i];
            var row = new Rect(0, i * 44, width, 40);
            TitleSurfaces.IconTile(row, selected == set, Mouse.IsOver(row));
            TitleWidgets.Label(row.ContractedBy(6), Dialog_TitleIconSets.SetLabel(set));
            if (!Widgets.ButtonInvisible(row)) continue;
            selected = set;
            gridScroll = Vector2.zero;
        }
        Widgets.EndScrollView();
    }

    private void DrawIcons(Rect area)
    {
        float width = area.width - 18;
        var icons = selected.icons;
        var current = TitleIcons.Get(draft.iconName, draft.AutomaticRank, draft.tier);
        Widgets.BeginScrollView(area, ref gridScroll, new Rect(0, 0, width, FeatureWidgets.Height(icons.Count, width, gap: 5)));
        for (int i = 0; i < icons.Count; i++)
        {
            var icon = icons[i];
            Rect tile = FeatureWidgets.Cell(i, width, 0, gap: 5);
            TitleSurfaces.IconTile(tile, icon.texture == current, Mouse.IsOver(tile));
            Widgets.DrawTextureFitted(new Rect(tile.center.x - 28, tile.y + 4, 56, 56), icon.texture, 1);
            TitleWidgets.Label(new Rect(tile.x, tile.yMax - 42, tile.width, 40),
                icon.Label, font: GameFont.Tiny, align: TextAnchor.MiddleCenter, wrap: true);
            if (!Widgets.ButtonInvisible(tile)) continue;
            draft.iconName = icon.texturePath;
            Close();
        }
        Widgets.EndScrollView();
    }
}
