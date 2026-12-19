using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Windows;

/// <summary>Chooses an explicit insignia or restores automatic tier tracking.</summary>
internal sealed class Dialog_TitleIcons(TitleDesign draft) : TitleWindow(375, 475)
{
    private readonly string[] names = Resources.CustomIcons.Keys.Order().ToArray();
    private Vector2 scroll;

    public override void DoWindowContents(Rect inRect)
    {
        RectDivider layout = Layout(inRect);
        Header(ref layout, EditorKeys.SelectIcon.Translate());
        TitleWidgets.Heading(layout.NewRow(28), EditorKeys.AutomaticIcon.Translate());
        if (TitleWidgets.Button(layout.NewRow(38), EditorKeys.FollowTier.Translate(draft.Tier.LabelCap)))
        {
            draft.iconName = null;
            Close();
        }
        TitleWidgets.Heading(layout.NewRow(28), EditorKeys.RankIcons.Translate());
        Rect area = layout;
        float width = area.width - 18;
        Widgets.BeginScrollView(area, ref scroll, new Rect(0, 0, width, FeatureWidgets.Height(names.Length, width, gap: 5)));
        for (int i = 0; i < names.Length; i++)
        {
            string name = names[i];
            Rect tile = FeatureWidgets.Cell(i, width, 0, gap: 5);
            TitleSurfaces.IconTile(tile, draft.iconName == name, Mouse.IsOver(tile));
            Widgets.DrawTextureFitted(new Rect(tile.center.x - 28, tile.y + 8, 56, 56), Resources.CustomIcons[name], 1);
            TitleTierDef tier = DefDatabase<TitleTierDef>.AllDefs.FirstOrDefault(t => name == $"RankIcon{(int)t.tier}");
            TitleWidgets.Label(new Rect(tile.x, tile.yMax - 33, tile.width, 26),
                tier?.label ?? name, font: GameFont.Tiny, align: TextAnchor.MiddleCenter);
            if (!Widgets.ButtonInvisible(tile))
                continue;
            draft.iconName = name;
            Close();
        }
        Widgets.EndScrollView();
    }
}
