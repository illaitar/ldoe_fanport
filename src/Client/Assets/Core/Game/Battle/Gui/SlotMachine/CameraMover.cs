// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.CameraMover
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class CameraMover
    {
        private readonly global::Assets.Core.Game.Battle.CameraSystem.CameraSystemController _cameraController;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.MoveCameraCurvesSo _curvesForMove;
        private bool _isMoved;

        public float MoveDuration
        {
            // PORTED_RVA: 0x4c99f34
            get => _cameraController.CustomMove.Duration;
        }

        public float ReturnDuration
        {
            // PORTED_RVA: 0x4c99f58
            get => _cameraController.CustomRotation.Duration;
        }

        public bool IsInProcess
        {
            // PORTED_RVA: 0x4c99f7c
            get => _cameraController.CustomMove.IsPlaying;
        }

        // PORTED_RVA: 0x4c99fa0
        public CameraMover(global::Assets.Core.Game.Battle.CameraSystem.CameraSystemController cameraController, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.MoveCameraCurvesSo curvesForMove)
        {
            _cameraController = cameraController;
            _curvesForMove = curvesForMove;
        }

        // PORTED_RVA: 0x4c99fe4
        public void MoveCameraToPosition(global::UnityEngine.Vector3 cameraPosition, global::UnityEngine.Vector3 cameraMiddlePosition, global::UnityEngine.Vector3 cameraRotation, global::System.Action<global::Assets.Core.Any.Tween.TweenAnimation> actionOnMoveFinish = default, bool withoutAnimation = false)
        {
            if (_isMoved)
            {
                return;
            }
            _isMoved = true;
            _cameraController.SetCustomMove(true);
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.MoveCameraCurve curve = _curvesForMove.EnterCameraCurve;
            float duration = withoutAnimation ? 0f : curve.Duration;
            _cameraController.CustomMove.Duration = duration;
            _cameraController.CustomMove.From = _cameraController.CameraTransform.localPosition;
            _cameraController.CustomMove.To = cameraPosition;
            _cameraController.CustomMove.Point = cameraMiddlePosition;
            _cameraController.CustomMove.Curve = curve.LineCurve;
            _cameraController.CustomRotation.Duration = duration;
            _cameraController.CustomRotation.From = _cameraController.CameraTransform.localRotation.eulerAngles;
            _cameraController.CustomRotation.To = cameraRotation;
            _cameraController.CustomRotation.Curve = curve.RotationCurve;
            _cameraController.CustomMove.Play();
            _cameraController.CustomRotation.Play();
            if (actionOnMoveFinish != null)
            {
                _cameraController.CustomMove.AddOnFinish(actionOnMoveFinish);
            }
        }

        // PORTED_RVA: 0x4c9a210
        public float EvaluateAnimationProgress()
        {
            return _cameraController.CustomMove.EvaluateCurrentProgress();
        }

        // PORTED_RVA: 0x4c9a234
        public void ReturnCameraToOriginalPosition(global::System.Action<global::Assets.Core.Any.Tween.TweenAnimation> actionOnMoveFinish = default, bool withoutAnimation = false)
        {
            if (!_isMoved)
            {
                return;
            }
            _isMoved = false;
            global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine.MoveCameraCurve curve = _curvesForMove.ExitCameraCurve;
            float duration = withoutAnimation ? 0f : curve.Duration;
            _cameraController.CustomMove.Duration = duration;
            _cameraController.CustomMove.Curve = curve.LineCurve;
            _cameraController.CustomRotation.Curve = curve.RotationCurve;
            _cameraController.CustomRotation.Duration = duration;
            _cameraController.CustomMove.PlayInvert();
            _cameraController.CustomRotation.PlayInvert();
            // PORTED_RVA: 0x4c9a3d8
            _cameraController.CustomMove.AddOnFinish(_ => _cameraController.SetCustomMove(false));
            if (actionOnMoveFinish != null)
            {
                _cameraController.CustomMove.AddOnFinish(actionOnMoveFinish);
            }
        }

        // PORTED_RVA: 0x4c9a3bc
        public void Stop()
        {
            _cameraController.SetCustomMove(false);
        }
    }
}
