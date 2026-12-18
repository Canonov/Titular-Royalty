using TitularRoyalty.UI.Controls;
using TitularRoyalty.UI.Styling;
using UnityEngine;

namespace TitularRoyalty.UI.Panels;

/// <summary>Edits identity fields and reports a request to open the insignia picker.</summary>
internal static class TitleIdentityPanel
{
    public static bool Draw(Rect area, TitleDesign draft)
    {
        var seal = new Rect(area.x, area.y, 104, area.height);
        Widgets.DrawBoxSolidWithOutline(seal, TitleTheme.Tile, Mouse.IsOver(seal) ? TitleTheme.Accent : TitleTheme.FeatureBorder, 2);
        Widgets.DrawTextureFitted(new Rect(seal.x + 6, seal.y + 4, 92, seal.height - 28), TitleRowWidgets.Icon(draft), 1);
        TitleWidgets.Label(new Rect(seal.x, seal.yMax - 23, seal.width, 21),
            "TR_UI_ChangeIcon".Translate(), TitleTheme.Gold, GameFont.Tiny, TextAnchor.MiddleCenter);
        area.xMin += 118;
        float h = (area.height - 6) / 2, half = (area.width - 12) / 2;
        draft.label = TitleWidgets.Field(new Rect(area.x, area.y, half, h),
            "TR_UI_Primary".Translate(), draft.label, "TR_UI_Required".Translate());
        draft.labelFemale = TitleWidgets.Field(new Rect(area.xMax - half, area.y, half, h),
            "TR_Female".Translate(), draft.labelFemale, "TR_UI_Fallback".Translate());
        area.yMin += h + 6;
        var tier = new Rect(area.x, area.y, area.width * .32f, h);
        TitleWidgets.Label(new Rect(tier.x, tier.y, tier.width, 20), "TR_UI_Tier".Translate(), TitleTheme.Muted, GameFont.Tiny);
        tier.yMin += 20;
        if (TitleWidgets.Button(tier, draft.Tier.LabelCap + "  ▾"))
            Find.WindowStack.Add(new FloatMenu(DefDatabase<TitleTierDef>.AllDefs.OrderBy(t => t.tier)
                .Select(t => new FloatMenuOption(t.LabelCap, () => draft.tier = t.tier)).ToList()));
        area.xMin = tier.xMax + 10;
        draft.description = TitleWidgets.Field(area, "TR_Description".Translate(), draft.description, "TR_UI_Optional".Translate());
        return Widgets.ButtonInvisible(seal);
    }
}
