using UnityEngine;

namespace TitularRoyalty;

/// <summary>Edits the parent window’s draft using searchable, collapsible feature categories.</summary>
public sealed class Dialog_TitleFeatures : Window
{
    private readonly TitleDesign draft;
    private readonly HashSet<TitleFeatureCategoryDef> collapsed = [];
    private string search = "";
    private Vector2 scroll;
    public override Vector2 InitialSize => new(780, 650);

    public Dialog_TitleFeatures(TitleDesign draft)
    {
        this.draft = draft;
        doCloseX = doCloseButton = forcePause = true;
    }

    /// <summary>Formats downside points, the tier minimum and remaining perk points.</summary>
    public static string Budget(TitleDesign design) =>
        "TR_Budget".Translate(design.Downside, design.Tier.minimum, design.Balance).Colorize(
            design.Downside < design.Tier.minimum || design.Balance < 0 ? Color.red : Color.white);

    /// <summary>Shows selected features and available choices with the current point balance.</summary>
    public override void DoWindowContents(Rect rect)
    {
        Widgets.Label(new Rect(0, 0, rect.width - 36, 32), Budget(draft));
        Widgets.Label(new Rect(0, 36, 230, 30), "TR_Selected".Translate());
        float y = 66;
        DrawCards(draft.features.ToArray(), ref y);
        Widgets.Label(new Rect(0, y, 110, 32), "TR_Search".Translate());
        search = Widgets.TextField(new Rect(112, y, 320, 32), search);
        y += 42;
        var groups = DefDatabase<TitleFeatureDef>.AllDefs
            .Where(f => f.label.Contains(search, StringComparison.OrdinalIgnoreCase))
            .GroupBy(f => f.category).OrderBy(g => g.Key.order).ToList();
        float height = groups.Sum(g => 36 + (collapsed.Contains(g.Key) ? 0 : (g.Count() + 2) / 3 * 48));
        Widgets.BeginScrollView(new Rect(0, y, rect.width, rect.height - y - 48), ref scroll,
            new Rect(0, 0, rect.width - 18, height));
        y = 0;
        foreach (var group in groups)
        {
            var category = group.Key;
            if (Widgets.ButtonText(new Rect(0, y, rect.width - 22, 32),
                (collapsed.Contains(category) ? "+ " : "− ") + category.LabelCap))
                if (!collapsed.Add(category)) collapsed.Remove(category);
            y += 36;
            if (!collapsed.Contains(category)) DrawCards(group.ToArray(), ref y);
        }
        Widgets.EndScrollView();
    }

    /// <summary>Toggles features through the draft so the same exclusion rules apply in both lists.</summary>
    private void DrawCards(TitleFeatureDef[] features, ref float y)
    {
        for (int i = 0; i < features.Length; i++)
        {
            var f = features[i];
            var card = new Rect(i % 3 * 238, y + i / 3 * 48, 232, 44);
            bool selected = draft.features.Contains(f);
            if (selected) Widgets.DrawHighlightSelected(card);
            Widgets.DrawHighlightIfMouseover(card);
            Widgets.DrawTextureFitted(new Rect(card.x + 4, card.y + 6, 32, 32),
                ContentFinder<Texture2D>.Get(f.iconPath ?? "UI/Gizmos/givetitleicon"), 1);
            Widgets.Label(new Rect(card.x + 42, card.y + 10, 190, 30),
                $"{f.LabelCap} ({f.points:+0;-0;0})");
            TooltipHandler.TipRegion(card, f.description);
            if (Widgets.ButtonInvisible(card)) draft.ToggleFeature(f);
        }
        y += (features.Length + 2) / 3 * 48;
    }
}
