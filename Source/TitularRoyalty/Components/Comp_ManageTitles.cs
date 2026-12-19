using TitularRoyalty.UI.Windows;
using UnityEngine;

namespace TitularRoyalty;

/// <summary>Adds title management and heir selection to thrones.</summary>
public class Comp_ManageTitles : ThingComp
{
    public CompProperties_ManageTitles Props => (CompProperties_ManageTitles)props;

    /// <summary>Adds the manage titles command alongside existing gizmos.</summary>
    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        foreach (var gizmo in base.CompGetGizmosExtra())
        {
            yield return gizmo;
        }

        var manageTitlesGizmo = new Command_Action
        {
            icon = ContentFinder<Texture2D>.Get(Props.managetitlesIconPath),
            defaultLabel = "TR_Command_managetitles_label".Translate(),
            defaultDesc = "TR_Command_managetitles_desc".Translate(),
            action = delegate
            {
                var window = new Dialog_ManageTitles();
                Find.WindowStack.Add(window);
            }
        };

        yield return manageTitlesGizmo;
    }

    /// <summary>Offers management and allows eligible holders to nominate a lower-ranked heir.</summary>
    public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
    {
        yield return new FloatMenuOption("TR_Command_managetitles_label".Translate(), delegate
        {
            var window = new Dialog_ManageTitles();
            Find.WindowStack.Add(window);
        }, iconTex: Resources.CrownIcon, iconColor: Color.white);

        if (selPawn.PlayerTitle is not { canBeInherited: true } selPawnTitle) yield break;

        var setHeirOption = new FloatMenuOption("TR_Command_setheir_label".Translate(selPawn.Name.ToStringShort),
            delegate { Find.Targeter.BeginTargeting(TargetingParameters.ForColonist(), SetHeirAction); });

        yield return setHeirOption;

        void SetHeirAction(LocalTargetInfo targetinfo)
        {
            var targetPawnTitle = targetinfo.Pawn.PlayerTitle;

            if (targetPawnTitle == null || targetPawnTitle.seniority < selPawnTitle.seniority)
            {
                selPawn.royalty.SetHeir(targetinfo.Pawn, Faction.OfPlayer);
                Messages.Message(
                    "TR_setheir_success".Translate(selPawn.Name.ToStringShort, targetinfo.Pawn.Name.ToStringShort),
                    MessageTypeDefOf.NeutralEvent);

            }
            else
            {
                Messages.Message("TR_setheir_failed_sameorhighertitle".Translate(targetinfo.Pawn.Name.ToStringShort), MessageTypeDefOf.RejectInput);
            }
        }
    }
}
