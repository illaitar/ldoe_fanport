// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterZoomOutLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterZoomOutLocationActionView : LocationActionView<CharacterZoomOutLocationAction, CharacterZoomOutLocationActionViewDescription>
    {
        private CharacterZoomOutLocationAction _characterZoomOutLocationAction;
        private float _pinchStartDistanceValue;
        private AnimationCurve _curve;
        private AnimationCurve _outCurve;
        private float _timer;
        private bool _animationActivated;
        private CharacterAnimatorController _animator;
        private float _stopHeight;

        // PORTED_RVA: 0x45f58ac
        public CharacterZoomOutLocationActionView(GameManager manager, BattleController battleController, CharacterZoomOutLocationAction action)
            : base(manager, battleController, action)
        {
            _characterZoomOutLocationAction = action;
            _characterZoomOutLocationAction.OnUpdate += OnUpdate;
            _characterZoomOutLocationAction.OnStop += OnStop;
            _pinchStartDistanceValue = BattleController.CameraSystemController.CameraDistance;
            _curve = manager.References.CurveReferences.GetByKey("CharacterZoomOutCameraHeight");
            _outCurve = manager.References.CurveReferences.GetByKey("CharacterZoomOutCameraHeightOut");
            CharacterController characterController = battleController.Characters[action.Character];
            _animator = characterController.CharacterContainer.AnimatorController;
            _animator.LookOut();
            _animationActivated = true;
        }

        // PORTED_RVA: 0x45f5b8c
        private void OnStop()
        {
            _animator.StopLookOut();
            _animator.StopActionStance();
            _stopHeight = BattleController.CameraSystemController.TargetCameraDistance - _pinchStartDistanceValue;
        }

        // PORTED_RVA: 0x45f5be4
        private void OnUpdate(double delta)
        {
            _timer += (float)delta;
            float progress = _characterZoomOutLocationAction.GetProgress();
            if (!Action.ExitSequence)
            {
                float t = progress > 1f ? 1f : progress;
                float curveValue = _curve.Evaluate(t);
                BattleController.CameraSystemController.SetCameraDistance(_pinchStartDistanceValue + _pinchStartDistanceValue * curveValue * ViewDescription.HeightMultiplier);
                return;
            }

            float outT = Mathf.Clamp(progress, 1f, 2f) - 1f;
            float outValue = _outCurve.Evaluate(outT);
            BattleController.CameraSystemController.SetCameraDistance(_pinchStartDistanceValue + outValue * _stopHeight * ViewDescription.HeightMultiplier);
            StopStance();
        }

        // PORTED_RVA: 0x45f5d24
        private void StopStance()
        {
            if (_animationActivated && Action.Description.Delay + ViewDescription.ExitTime <= _timer)
            {
                _animator.StopActionStance();
                _animationActivated = false;
            }
        }

        // PORTED_RVA: 0x45f5dc4
        protected override void OnActionComplete(ILocationAction action)
        {
            if (_animationActivated)
            {
                _animator.StopActionStance();
                _animationActivated = false;
            }
        }

        // PORTED_RVA: 0x45f5df8
        protected override void OnDispose()
        {
            BattleController.CameraSystemController.ResetCameraDistance();
            _characterZoomOutLocationAction.OnUpdate -= OnUpdate;
            _characterZoomOutLocationAction.OnStop -= OnStop;
        }
    }
}
