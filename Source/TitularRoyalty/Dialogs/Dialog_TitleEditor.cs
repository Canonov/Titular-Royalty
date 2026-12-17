using UnityEngine;

namespace TitularRoyalty;

/// <summary>Edits a private copy of a title and commits only on acceptance.</summary>
public sealed class Dialog_TitleEditor : Window
{
    private readonly TitleDesign draft;
    public override Vector2 InitialSize => new(550, 410);
    public Dialog_TitleEditor(TitleDesign source)
    {
        draft = source.Copy();
        doCloseX = forcePause = true;
    }

    /// <summary>Draws identity, tier, icon and budget controls and opens the feature picker.</summary>
    public override void DoWindowContents(Rect rect)
    {
        string Field(string key, float y, string value)
        {
            Widgets.Label(new Rect(0, y, 145, 32), key.Translate());
            return Widgets.TextField(new Rect(148, y, 310, 30), value ?? "");
        }
        draft.label = Field("TR_Name", 6, draft.label);
        draft.labelFemale = Field("TR_Female", 44, draft.labelFemale);
        draft.description = Field("TR_Description", 82, draft.description);
        if (Widgets.ButtonText(new Rect(0, 126, 218, 34), draft.Tier.LabelCap))
            Find.WindowStack.Add(new FloatMenu(DefDatabase<TitleTierDef>.AllDefs.OrderBy(t => t.tier)
                .Select(t => new FloatMenuOption(t.LabelCap, () => draft.tier = t.tier)).ToList()));
        if (Widgets.ButtonText(new Rect(230, 126, 228, 34), draft.iconName ?? "TR_Icon".Translate().ToString()))
        {
            var options = Resources.CustomIcons.Select(pair => new FloatMenuOption(pair.Key,
                () => draft.iconName = pair.Key, pair.Value, Color.white)).ToList();
            options.Insert(0, new FloatMenuOption("TR_Icon".Translate(), () => draft.iconName = null));
            Find.WindowStack.Add(new FloatMenu(options));
        }
        if (Widgets.ButtonText(new Rect(0, 172, 458, 34), "TR_Features".Translate()))
            Find.WindowStack.Add(new Dialog_TitleFeatures(draft));
        Widgets.Label(new Rect(0, 214, 505, 56), string.Join(", ", draft.features.Select(f => f.LabelCap.ToString())));
        Widgets.Label(new Rect(0, 270, 505, 52), Dialog_TitleFeatures.Budget(draft));
        if (Widgets.ButtonText(new Rect(0, 330, 160, 34), "Cancel".Translate())) Close();
        if (Widgets.ButtonText(new Rect(340, 330, 160, 34), "Accept".Translate(), active: draft.Valid) &&
            Find.PlayerTitles.Save(draft)) Close();
    }
}
