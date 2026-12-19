using TitularRoyalty.UI.Windows;
using Verse.AI;
using UnityEngine;

namespace TitularRoyalty;

/// <summary>Opens the staff’s title picker for a targeted pawn.</summary>
[UsedImplicitly] // Used by Staff
public class Verb_TitleGranter : Verb_CastBase
{
    public override Texture2D UIIcon => Resources.CrownIcon;

    public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true) => true;

    /// <summary>Opens the picker only for a pawn with a royalty tracker.</summary>
    protected override bool TryCastShot()
    {
        if (!(currentTarget.Thing is Pawn) || currentTarget.Pawn.royalty == null) return false;

        var window = new Dialog_ChooseTitles(currentTarget.Pawn);
        Find.WindowStack.Add(window);

        return true;
    }
}
