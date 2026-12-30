// PORTED_CLASS: Assets.Core.Any.FollowPoint
using Assets.Core.Game;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any
{
    public class FollowPoint : ControllerBase
    {
        private bool _updatePos;
        private Vector3 _point;
        private Canvas _canvas;
        private Camera _camera;
        private bool _hasLast;
        private bool _parkedOffscreen;
        private Vector3 _lastPoint;
        private Vector3 _lastCamPos;
        private Quaternion _lastCamRot;
        private float _lastCamFov;

        // PORTED_RVA: 0x531965c
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _canvas = canvas;
            _camera = targetCamera;
            _hasLast = false;
            if (!_updatePos)
            {
                enabled = false;
            }
        }

        // PORTED_RVA: 0x531968c
        public void UpdatePoint(Vector3 point)
        {
            _point = point;
            _hasLast = false;
        }

        // PORTED_RVA: 0x5319698
        public void SetPosition(Vector3 point)
        {
            _point = point;
            _hasLast = false;
            UpdatePosition();
        }

        // PORTED_RVA: 0x531973c
        public void Follow(Vector3 point)
        {
            _point = point;
            _hasLast = false;
            UpdatePosition();
            _updatePos = true;
            enabled = true;
        }

        // PORTED_RVA: 0x5319760
        public void Stop()
        {
            _updatePos = false;
            enabled = false;
        }

        // PORTED_RVA: 0x5319768
        private void LateUpdate()
        {
            if (!_updatePos || _camera == null || _canvas == null)
            {
                return;
            }
            Transform camT = _camera.transform;
            Vector3 camPos = camT.position;
            Quaternion camRot = camT.rotation;
            float camFov = _camera.fieldOfView;
            if (_hasLast &&
                (_point - _lastPoint).sqrMagnitude < 1e-6f &&
                (camPos - _lastCamPos).sqrMagnitude < 1e-6f &&
                Quaternion.Angle(camRot, _lastCamRot) < 0.01f &&
                Mathf.Abs(camFov - _lastCamFov) < 0.01f)
            {
                return;
            }
            _lastPoint = _point;
            _lastCamPos = camPos;
            _lastCamRot = camRot;
            _lastCamFov = camFov;
            _hasLast = true;

            Vector3 vp = _camera.WorldToViewportPoint(_point);
            bool offscreen = vp.z <= 0f || vp.x < -0.25f || vp.x > 1.25f || vp.y < -0.25f || vp.y > 1.25f;
            if (offscreen)
            {
                if (!_parkedOffscreen)
                {
                    UpdatePosition();
                    _parkedOffscreen = true;
                }
                return;
            }
            _parkedOffscreen = false;
            UpdatePosition();
        }

        // PORTED_RVA: 0x53196a4
        private void UpdatePosition()
        {
            CachedTransform.position = _canvas.PositionFromTransfToRectTransf(_point, _camera);
            Vector3 localPosition = CachedTransform.localPosition;
            if (localPosition.z != 0f)
            {
                CachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            }
        }

        // PORTED_RVA: 0x5319778
        public override void Dispose()
        {
            _updatePos = false;
            _hasLast = false;
            enabled = false;
        }

        // PORTED_RVA: 0x5319780
        public FollowPoint()
        {
        }
    }
}
