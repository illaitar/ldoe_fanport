// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseDragBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public sealed class UseDragBoxLocationActionView : LocationActionView<UseDragBoxLocationAction, AnimationIndexLocationActionViewDescription>
    {
        private readonly DragBoxController _dragBoxController;
        private readonly CharacterAnimatorController _animatorController;

        // PORTED_RVA: 0x465e004
        public UseDragBoxLocationActionView(GameManager manager, BattleController battleController, UseDragBoxLocationAction action)
            : base(manager, battleController, action)
        {
            Action.DelayComplete += OnDelayComplete;
            _dragBoxController = BattleController.LocationController.ObjectsCollection.LocationDragBoxes[Action.DragBoxObjectModel];
            _animatorController = BattleController.Characters[Action.Character].CharacterContainer.AnimatorController;
        }

        // PORTED_RVA: 0x465e20c
        protected override void OnInit()
        {
            base.OnInit();
            _dragBoxController.Collider.enabled = false;
            if (!Action.DragBoxObjectModel.Broken)
            {
                _animatorController.TakeTheBox(ViewDescription.AnimationIndex);
                if (!string.IsNullOrEmpty(ViewDescription.DragBoxUseAnimation))
                {
                    _dragBoxController.Container.BoxAnimator.SetTrigger(ViewDescription.DragBoxUseAnimation);
                }
            }
            else
            {
                _animatorController.SetTool(null);
                _animatorController.Gather();
            }

            _dragBoxController.HideInfection();
        }

        // PORTED_RVA: 0x465e34c
        private void OnDelayComplete()
        {
            if (!Action.Success)
            {
                _animatorController.RemoveDragBox(0);
                _animatorController.StopActionStance(true);
                return;
            }

            BattleController.Location.DragBoxObjects.RemoveItem(BattleController.Location.DragBoxObjects.GetIndex(Action.DragBoxObjectModel));
            _dragBoxController.Dispose();
            string sound = Manager.Player.RobodogModel != null && Action.Character == Manager.Player.RobodogModel.CharacterModel
                ? Manager.Player.RobodogModel.GetRandomDragSound()
                : "sounds_other_take_loot";
            Manager.SoundManager.PlaySound(sound);
        }

        // PORTED_RVA: 0x465e4ac
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x465e4b0
        protected override void OnDispose()
        {
            Action.DelayComplete -= OnDelayComplete;
            base.OnDispose();
        }
    }
}
