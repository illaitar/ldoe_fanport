// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DropDragBoxAnimationLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DropDragBoxAnimationLocationActionView : LocationActionView<InteractLocationAction<SimpleLocationActionDescription>, AnimationIndexLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4603b6c
        public DropDragBoxAnimationLocationActionView(GameManager manager, BattleController battleController, InteractLocationAction<SimpleLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            BattleController.Characters[(CharacterModel)Action.Owner].CharacterContainer.AnimatorController.DropTheBox(ViewDescription.AnimationIndex);
        }

        // PORTED_RVA: 0x4603cec
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
