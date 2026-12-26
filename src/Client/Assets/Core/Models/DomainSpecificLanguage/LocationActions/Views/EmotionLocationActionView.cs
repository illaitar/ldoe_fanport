// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.EmotionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class EmotionLocationActionView : LocationActionView<EmotionLocationAction, EmotionLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;

        // PORTED_RVA: 0x4603e34
        public EmotionLocationActionView(GameManager manager, BattleController battleController, EmotionLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = BattleController.Characters[Action.Character];
            Action.DelayComplete += OnCompleteDelay;
            Action.CompleteFirstPhase += OnCompleteFirstPhase;
        }

        // PORTED_RVA: 0x4604014
        private void SetRightHandIk()
        {
            if (ViewDescription.RightHandIkPoint != string.Empty)
            {
                CharacterController targetController = BattleController.Characters[(CharacterModel)Action.Target];
                if (targetController.CharacterContainer.TryGetPoint(ViewDescription.RightHandIkPoint, out Transform point))
                {
                    _characterController.CharacterContainer.AnimatorController.SetRightHandTransformIK(point, null);
                }
            }
        }

        // PORTED_RVA: 0x46041ac
        private void OnCompleteDelay()
        {
            SetRightHandIk();
            _characterController.PlayEmotion(Action.EmotionId);
        }

        // PORTED_RVA: 0x46041e8
        private void OnCompleteFirstPhase()
        {
            _characterController.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x4604218
        protected override void OnActionComplete(ILocationAction action)
        {
            _characterController.CharacterContainer.AnimatorController.StopActionStance(true);
        }

        // PORTED_RVA: 0x4604248
        protected override void OnDispose()
        {
            Action.DelayComplete -= OnCompleteDelay;
            Action.CompleteFirstPhase -= OnCompleteFirstPhase;
            base.OnDispose();
        }
    }
}
