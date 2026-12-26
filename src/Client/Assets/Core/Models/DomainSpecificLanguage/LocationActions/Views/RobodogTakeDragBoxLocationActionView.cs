// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RobodogTakeDragBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Pets;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RobodogTakeDragBoxLocationActionView : LocationActionView<RobodogTakeDragBoxLocationAction, AnimationIndexLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4646000
        public RobodogTakeDragBoxLocationActionView(GameManager manager, BattleController battleController, RobodogTakeDragBoxLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4646070
        protected override void OnInit()
        {
            base.OnInit();
            if (BattleController.Characters.TryGetValue(Action.Character, out CharacterController characterController))
            {
                characterController.CharacterContainer.AnimatorController.DropTheBox(0);
            }

            CharacterModel robodog = Action.Robodog;
            if (robodog != null && BattleController.Characters.TryGetValue(robodog, out CharacterController robodogController))
            {
                RobodogModel robodogModel = Manager.Player.RobodogModel;
                if (!robodogModel.IsOutOfEnergy)
                {
                    robodogController.CharacterContainer.AnimatorController.TakeTheBox(ViewDescription.AnimationIndex);
                }
                Manager.SoundManager.PlaySound(robodogModel.GetRandomDragSound());
            }
        }

        // PORTED_RVA: 0x46462c8
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
