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

        // PORTED_RVA: 0x531965c
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _canvas = canvas;
            _camera = targetCamera;
        }

        // PORTED_RVA: 0x531968c
        public void UpdatePoint(Vector3 point)
        {
            _point = point;
        }

        // PORTED_RVA: 0x5319698
        public void SetPosition(Vector3 point)
        {
            _point = point;
            UpdatePosition();
        }

        // PORTED_RVA: 0x531973c
        public void Follow(Vector3 point)
        {
            _point = point;
            UpdatePosition();
            _updatePos = true;
        }

        // PORTED_RVA: 0x5319760
        public void Stop()
        {
            _updatePos = false;
        }

        // PORTED_RVA: 0x5319768
        private void LateUpdate()
        {
            if (_updatePos)
            {
                UpdatePosition();
            }
        }

        // PORTED_RVA: 0x53196a4
        private void UpdatePosition()
        {
            CachedTransform.position = _canvas.PositionFromTransfToRectTransf(_point, _camera);
            Vector3 localPosition = CachedTransform.localPosition;
            CachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
        }

        // PORTED_RVA: 0x5319778
        public override void Dispose()
        {
            _updatePos = false;
        }

        // PORTED_RVA: 0x5319780
        public FollowPoint()
        {
        }
    }
}
