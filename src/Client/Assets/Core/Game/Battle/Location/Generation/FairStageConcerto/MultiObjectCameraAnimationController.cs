// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.MultiObjectCameraAnimationController
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.FairStageConcerto
{
    public sealed class MultiObjectCameraAnimationController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer _stageContainer;
        private readonly global::Assets.Core.Manager.ModelViews.CameraModelView _cameraViewModel;
        private readonly float _cameraLocationMaxDistance;
        private float _elapsedCameraAnimationTime;
        private global::System.ValueTuple<bool, bool> _cameraFollowingSettings = (false, false);

        // PORTED_RVA: 0x4b6c570
        public MultiObjectCameraAnimationController(global::Assets.Core.Game.Battle.Location.Generation.FairStageConcerto.FairStageConcertoLocationDecorContainer stageContainer, global::Assets.Core.Manager.ModelViews.CameraModelView cameraViewModel)
        {
            _stageContainer = stageContainer;
            _cameraViewModel = cameraViewModel;
            _cameraLocationMaxDistance = _stageContainer.MinimumCameraDistance + _stageContainer.CameraHeightAddition;
        }

        // PORTED_RVA: 0x4b6c630
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4b6c634
        public void UpdateCamera(float playerDistance, float deltaTime)
        {
            if (!_inited)
            {
                return;
            }
            bool isPlayerWithinStageRadius = playerDistance <= _stageContainer.StartCameraAnimationDistance;
            if (!isPlayerWithinStageRadius && !_cameraFollowingSettings.Item1)
            {
                return;
            }
            _elapsedCameraAnimationTime += deltaTime;
            if (_cameraFollowingSettings.Item2 != isPlayerWithinStageRadius)
            {
                _elapsedCameraAnimationTime = Mathf.Clamp(_stageContainer.CameraAnimationTimeDuration - _elapsedCameraAnimationTime, 0f, _stageContainer.CameraAnimationTimeDuration);
                UpdateCameraFollowingSettings(isPlayerWithinStageRadius);
            }
            if (CheckResetCameraFollowing())
            {
                ResetCameraFollowing();
            }
            else
            {
                AnimateCameraFollowing();
            }
        }

        // PORTED_RVA: 0x4b6c6f4
        private bool CheckResetCameraFollowing()
        {
            return !_cameraFollowingSettings.Item2 && _cameraFollowingSettings.Item1 && _elapsedCameraAnimationTime >= _stageContainer.ResetCameraTime && _cameraViewModel.IsOnTargetPosition;
        }

        // PORTED_RVA: 0x4b6c6e8
        private void UpdateCameraFollowingSettings(bool isPlayerWithinStageRadius)
        {
            if (isPlayerWithinStageRadius)
            {
                SetFollowingStageSettings();
            }
            else
            {
                SetFollowingCharacterSettings();
            }
        }

        // PORTED_RVA: 0x4b6c808
        private void AnimateCameraFollowing()
        {
            AnimationCurve curve = _cameraFollowingSettings.Item2 ? _stageContainer.CameraAnimation : _stageContainer.CameraOutAnimation;
            float t = Mathf.Abs(_stageContainer.CameraAnimationTimeDuration) > 0.01f ? _elapsedCameraAnimationTime / _stageContainer.CameraAnimationTimeDuration : 1f;
            float evaluated = curve.Evaluate(t);
            float distance = Mathf.Clamp(_stageContainer.MinimumCameraDistance + evaluated * _stageContainer.CameraHeightAddition, _stageContainer.MinimumCameraDistance, _cameraLocationMaxDistance);
            _cameraViewModel.SetCameraDistance(distance);
        }

        // PORTED_RVA: 0x4b6c8a4
        private void SetFollowingStageSettings()
        {
            _cameraFollowingSettings = (true, true);
            _cameraViewModel.SetFollowing(_stageContainer.CameraFollowSpeedModifier, _stageContainer.DrumPlayer, true, _stageContainer.CameraBlend);
        }

        // PORTED_RVA: 0x4b6c980
        private void SetFollowingCharacterSettings()
        {
            _cameraFollowingSettings = (true, false);
            _cameraViewModel.SetFollowing(_stageContainer.CameraUnFollowSpeedModifier, null, true, 0f);
        }

        // PORTED_RVA: 0x4b6c748
        private void ResetCameraFollowing()
        {
            _cameraFollowingSettings = (false, false);
            _elapsedCameraAnimationTime = 0f;
            _cameraViewModel.ResetFollowing(0f, _stageContainer.MinimumCameraDistance);
        }

        // PORTED_RVA: 0x4b6ca58
        protected override void OnDeactivate()
        {
        }
    }
}
