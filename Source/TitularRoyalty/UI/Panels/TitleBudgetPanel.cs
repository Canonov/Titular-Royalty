using TitularRoyalty.Localisation.UI;
using TitularRoyalty.UI.Styling;
using TitularRoyalty.UI.Widget;
using UnityEngine;

namespace TitularRoyalty.UI.Panels;

/// <summary>Shows the threshold and spending separately, with one repair amount for both checks.</summary>
internal static class TitleBudgetPanel
{
    public static void Draw(Rect area, TitleDesign draft)
    {
        TitleSurfaces.BudgetPanel(area);
        area = area.ContractedBy(9, 3);
        var evaluation = TitleValidation.Evaluate(draft);
        int earned = evaluation.Downsides, minimum = evaluation.Minimum, left = evaluation.Balance;
        DrawTotals(area, earned, minimum, left);

        area.yMin += 23;
        if (!evaluation.ConfigurationValid)
            TitleWidgets.Note(area, ManagerKeys.Repair.Translate(), TitleTheme.Warning);
        else
            DrawStatus(area, draft, earned, minimum, left);
    }

    private static void DrawStatus(Rect area, TitleDesign draft, int earned, int minimum, int left)
    {
        int missing = Math.Max(minimum - earned, -left);
        if (missing <= 0)
        {
            TitleWidgets.Note(area, BudgetKeys.Funded.Translate(), TitleTheme.Good);
            return;
        }

        string status = earned < minimum ? BudgetKeys.TierShortfall.Translate(draft.TierLabel, minimum - earned) + " " : "";
        if (left < 0)
            status += BudgetKeys.OverBudget.Translate(-left) + " ";

        status += earned < minimum ? BudgetKeys.EarnToQualify.Translate(missing) : BudgetKeys.RepairBudget.Translate(missing);
        TitleWidgets.Note(area, status, TitleTheme.Warning);
    }

    private static void DrawTotals(Rect area, int earned, int minimum, int left)
    {
        var totals = new Rect(area.x, area.y, area.width / 2, 23);
        FeatureWidgets.DrawPointIcon(totals.x, totals.center.y);
        Rect demands = totals;
        demands.xMin += 20;
        TitleWidgets.Label(demands, BudgetKeys.Demands.Translate(earned, minimum));
        totals.x += totals.width;
        string perks = BudgetKeys.Perks.Translate(earned - left, left);
        using (new TextBlock(GameFont.Small))
            FeatureWidgets.DrawPointIcon(Mathf.Max(totals.x, totals.xMax - Text.CalcSize(perks).x - 20), totals.center.y);
        totals.xMin += 20;
        TitleWidgets.Label(totals, perks, align: TextAnchor.MiddleRight);
    }
}
