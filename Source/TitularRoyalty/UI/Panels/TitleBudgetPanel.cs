using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Controls;
using UnityEngine;
using T = TitularRoyalty.UI.Styling.TitleTheme;
using static TitularRoyalty.UI.Controls.TitleWidgets;

namespace TitularRoyalty.UI.Panels;

/// <summary>Shows the threshold and spending separately, with one repair amount for both checks.</summary>
internal static class TitleBudgetPanel
{
    public static void Draw(Rect area, TitleDesign draft)
    {
        TitleSurfaces.BudgetPanel(area);
        area = area.ContractedBy(9, 3);
        int earned = draft.Downside, minimum = draft.Tier.minimum, left = draft.Balance;
        var totals = new Rect(area.x, area.y, area.width / 2, 23);
        FeatureWidgets.DrawPointIcon(totals.x, totals.center.y);
        var demands = totals;
        demands.xMin += 20;
        Label(demands, $"Demands   {earned} earned  ·  {minimum} required");
        totals.x += totals.width;
        string perks = $"Perks   {earned - left} spent  ·  {left} left";
        using (new TextBlock(GameFont.Small))
            FeatureWidgets.DrawPointIcon(Mathf.Max(totals.x, totals.xMax - Text.CalcSize(perks).x - 20), totals.center.y);
        totals.xMin += 20;
        Label(totals, perks, align: TextAnchor.MiddleRight);
        area.yMin += 23;
        int missing = Math.Max(minimum - earned, -left);
        string status = missing <= 0 ? "TR_UI_Funded".Translate() :
            (earned < minimum ? $"{draft.Tier.LabelCap} needs {minimum - earned} more. " : "") +
            (left < 0 ? $"Over budget by {-left}. " : "") +
            $"Earn {missing} more" + (earned < minimum ? " to qualify." : " or remove perks.");
        Note(area, status, missing > 0 ? T.Warning : T.Good);
    }
}
