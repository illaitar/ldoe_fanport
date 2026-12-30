// PORTED_CLASS: Assets.Core.Any.FollowUi
using Assets.Core.Game;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowUi : ControllerBase
    {
        private bool _isFollowing;
        private Canvas _canvas;
        private Camera _camera;
        private float _heightTarget;
        private Vector3 _lastTargetPos;
        private Vector3 _lastCamPos;
        private Quaternion _lastCamRot;
        private bool _hasLastPos;
        // PORTED_RVA: 0x531b778
        private static FollowEmptyTarget _emptyTarget = new FollowEmptyTarget();
        private IFollowTarget _followTarget = _emptyTarget;

        private void Awake()
        {
            if (!_isFollowing)
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x531b35c
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _canvas = canvas;
            _camera = targetCamera;
        }

        // PORTED_RVA: 0x531b38c
        public void Follow(IFollowTarget followTarget, float heightTarget = 0f)
        {
            if (!followTarget.IsAvailable)
            {
                AnalyticsManager.TrackClientError("error_id_54_reason_null", "");
                return;
            }

            _followTarget = followTarget;
            _heightTarget = heightTarget;
            _isFollowing = true;
            _hasLastPos = false;
            enabled = true;
            UpdatePosition();
        }

        // PORTED_RVA: 0x531b610
        public void StopFollow()
        {
            _isFollowing = false;
            _hasLastPos = false;
            enabled = false;
            _followTarget.DisposeIfNeeded();
            _followTarget = _emptyTarget;
        }

        // PORTED_RVA: 0x531b6f4
        private void LateUpdate()
        {
            if (!_isFollowing)
            {
                enabled = false;
                return;
            }
            UpdatePosition();
        }

        // PORTED_RVA: 0x531b4c8
        private void UpdatePosition()
        {
            Vector3 position = _followTarget.GetPosition();
            position.y += _heightTarget;
            if (_camera != null)
            {
                Transform camTr = _camera.transform;
                Vector3 camPos = camTr.position;
                Quaternion camRot = camTr.rotation;
                if (_hasLastPos &&
                    (position - _lastTargetPos).sqrMagnitude < 1e-6f &&
                    (camPos - _lastCamPos).sqrMagnitude < 1e-6f &&
                    Quaternion.Dot(camRot, _lastCamRot) > 0.999999f)
                {
                    return;
                }
                _lastTargetPos = position;
                _lastCamPos = camPos;
                _lastCamRot = camRot;
                _hasLastPos = true;
            }
            CachedTransform.position = _canvas.PositionFromTransfToRectTransf(position, _camera);
            Vector3 localPosition = CachedTransform.localPosition;
            CachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y, 1000f);
        }

        // PORTED_RVA: 0x531b704
        public override void Dispose()
        {
            StopFollow();
        }

        // PORTED_RVA: 0x531b708
        public FollowUi()
        {
        }
    }
}
