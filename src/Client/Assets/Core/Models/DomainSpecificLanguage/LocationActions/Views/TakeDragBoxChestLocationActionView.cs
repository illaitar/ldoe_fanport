// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TakeDragBoxChestLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TakeDragBoxChestLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, AnimationIndexLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46542c8
        public TakeDragBoxChestLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action) : base(manager, battleController, action)
        {
            action.DelayComplete += OnDelayComplete;
        }

        // PORTED_RVA: 0x465439c
        protected override void OnInit()
        {
            base.OnInit();
            CharacterAnimatorController animator = BattleController.Characters[Action.Character].CharacterContainer.AnimatorController;
            animator.TakeTheBox(ViewDescription.AnimationIndex);
        }

        // PORTED_RVA: 0x46544c4
        protected virtual void OnDelayComplete()
        {
        }

        // PORTED_RVA: 0x46544c8
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Manager.SoundManager != null)
            {
                Manager.SoundManager.PlaySound("sounds_other_take_loot");
            }
        }

        // PORTED_RVA: 0x4654574
        protected override void OnDispose()
        {
            Action.DelayComplete -= OnDelayComplete;
            base.OnDispose();
        }
    }
}
