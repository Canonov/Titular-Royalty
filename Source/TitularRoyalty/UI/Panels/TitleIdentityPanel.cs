using TitularRoyalty.UI.Controls;
using UnityEngine;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Panels;

/// <summary>Edits identity fields and reports a request to open the insignia picker.</summary>
internal static class TitleIdentityPanel
{
    public static bool Draw(Rect area, TitleDesign draft)
    {
        var seal = new Rect(area.x, area.y, 104, area.height);
        Widgets.DrawBoxSolidWithOutline(seal, T.Tile, Mouse.IsOver(seal) ? T.Accent : T.FeatureBorder, 2);
        Widgets.DrawTextureFitted(new Rect(seal.x + 6, seal.y + 4, 92, seal.height - 28), TitleRowWidgets.Icon(draft), 1);
        Label(new Rect(seal.x, seal.yMax - 23, seal.width, 21), "TR_UI_ChangeIcon".Translate(), T.Gold, GameFont.Tiny, TextAnchor.MiddleCenter);
        area.xMin += 118;
        float h = (area.height - 6) / 2, half = (area.width - 12) / 2;
        draft.label = Field(new Rect(area.x, area.y, half, h), "TR_UI_Primary".Translate(), draft.label, "TR_UI_Required".Translate());
        draft.labelFemale = Field(new Rect(area.xMax - half, area.y, half, h), "TR_Female".Translate(), draft.labelFemale, "TR_UI_Fallback".Translate());
        area.yMin += h + 6;
        var tier = new Rect(area.x, area.y, area.width * .32f, h);
        Label(new Rect(tier.x, tier.y, tier.width, 20), "TR_UI_Tier".Translate(), T.Muted, GameFont.Tiny);
        tier.yMin += 20;
        if (Button(tier, draft.Tier.LabelCap + "  ▾"))
            Find.WindowStack.Add(new FloatMenu(DefDatabase<TitleTierDef>.AllDefs.OrderBy(t => t.tier)
                .Select(t => new FloatMenuOption(t.LabelCap, () => draft.tier = t.tier)).ToList()));
        area.xMin = tier.xMax + 10;
        draft.description = Field(area, "TR_Description".Translate(), draft.description, "TR_UI_Optional".Translate());
        return Widgets.ButtonInvisible(seal);
    }
}
