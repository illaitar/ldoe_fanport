// PORTED_CLASS: Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.AnimateMaterialByRequirementExtension
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;

namespace Assets.Core.Game.Battle.Character.ExtensionCharacterControllers
{
    public class AnimateMaterialByRequirementExtension : RequirementExtension
    {
        private readonly AnimateMaterialByRequirementExtensionContainer _container;
        private bool _isEnabled;

        // PORTED_RVA: 0x4bcde14
        public AnimateMaterialByRequirementExtension(GameManager manager, BattleController battleController, CharacterController controller, RequirementExtensionDescription description)
            : base(manager, battleController, controller, description)
        {
            _container = FindContainerWithId<AnimateMaterialByRequirementExtensionContainer>(_description.ComponentOnPrefabId);
        }

        // PORTED_RVA: 0x4bce110
        protected override void UpdateState(bool immediate)
        {
            if (_container == null)
            {
                return;
            }
            bool isEnabled = _description.Requirement.Check(_controller.Model, _manager.EntityContext.Arguments);
            if (_isEnabled == isEnabled)
            {
                return;
            }
            _isEnabled = isEnabled;
            if (_isEnabled)
            {
                FadeInAnimateMaterial();
            }
            else
            {
                FadeOutAnimateMaterial();
            }
        }

        // PORTED_RVA: 0x4bce270
        private void FadeInAnimateMaterial()
        {
            if (_container.FadeInOutCurve.IsPlaying)
            {
                _container.FadeInOutCurve.Stop();
                float progress = _container.FadeInOutCurve.Progress;
                _container.FadeInOutCurve.Play();
                _container.FadeInOutCurve.SetCurrentAnimationTimeStamp((1f - progress) * _container.FadeInOutCurve.Duration);
                _container.LoopAnimation.Delay = progress * _container.FadeInOutCurve.Duration;
            }
            else
            {
                _container.FadeInOutCurve.Delay = 0f;
                _container.FadeInOutCurve.Play();
                _container.LoopAnimation.Delay = _container.FadeInOutCurve.Duration;
            }
            _container.LoopAnimation.ChangeLoopState(true);
            _container.LoopAnimation.Play();
        }

        // PORTED_RVA: 0x4bce370
        private void FadeOutAnimateMaterial()
        {
            if (_container.FadeInOutCurve.IsPlaying)
            {
                _container.FadeInOutCurve.Stop();
                float progress = _container.FadeInOutCurve.Progress;
                _container.FadeInOutCurve.PlayInvert();
                _container.FadeInOutCurve.SetCurrentAnimationTimeStamp((1f - progress) * _container.FadeInOutCurve.Duration);
                _container.LoopAnimation.Stop();
                return;
            }
            float loopProgress = _container.LoopAnimation.Progress;
            _container.LoopAnimation.ChangeLoopState(false);
            _container.FadeInOutCurve.Delay = (1f - loopProgress) * _container.LoopAnimation.Duration
                + (_container.LoopAnimation.IsFirstPinPongPhase ? _container.LoopAnimation.Duration : 0f);
            _container.FadeInOutCurve.PlayInvert();
        }
    }
}
