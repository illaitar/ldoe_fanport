// PORTED_CLASS: Assets.Core.Any.FollowUiPointer
using Assets.Core.Any.Math;
using Assets.Core.Game;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Any
{
    public class FollowUiPointer : ControllerBase
    {
        [Space]
        public Image PointerIcon;
        public float PointerOffset = 60f;
        [Space]
        public RectTransform PointerTransform;
        public RectTransform RootTransform;
        [Space]
        public float BorderOffset = 10f;
        public RectTransform BorderRect;
        // PORTED_RVA: 0x531bcd8
        private static FollowEmptyTarget _emptyTarget = new FollowEmptyTarget();
        protected FollowTarget _followTarget = _emptyTarget;
        private bool _isEnabled = false;
        private bool _isFollowing;
        private bool _cachedIconsEnabled;
        private Vector3[] _cornersRect;
        private Canvas _canvas;

        // PORTED_RVA: 0x531b7f8
        public virtual void Init(Canvas canvas)
        {
            _canvas = canvas;
            _cornersRect = new Vector3[4];
            BorderRect.GetWorldCorners(_cornersRect);
            for (int i = 0; i < _cornersRect.Length; i++)
            {
                _cornersRect[i].z = 0f;
            }

            Vector3 localPosition = PointerTransform.localPosition;
            localPosition.y -= PointerOffset;
            PointerTransform.localPosition = localPosition;
            ActivateIcons(false);
        }

        // PORTED_RVA: 0x531b8fc
        private void LateUpdate()
        {
            if (_isEnabled && _isFollowing)
            {
                UpdatePosition();
            }

            OnLateUpdate();
        }

        // PORTED_RVA: 0x531bb1c
        public override void Dispose()
        {
            StopFollow();
        }

        // PORTED_RVA: 0x531bbbc
        public void Follow(FollowTarget followTarget)
        {
            _followTarget.DisposeIfNeeded();
            _followTarget = followTarget;
            _isFollowing = true;
            UpdatePosition();
        }

        // PORTED_RVA: 0x531bb20
        public void StopFollow()
        {
            ActivateIcons(false);
            _isFollowing = false;
            _followTarget.DisposeIfNeeded();
            _followTarget = _emptyTarget;
        }

        // PORTED_RVA: 0x531bc18
        protected virtual void ActivateIcons(bool state)
        {
            if (_cachedIconsEnabled != state)
            {
                _cachedIconsEnabled = state;
                PointerIcon.enabled = state;
            }
        }

        // PORTED_RVA: 0x531b930
        private void UpdatePosition()
        {
            Vector3 targetPosition = _followTarget.GetPosition();
            targetPosition.z = 0f;
            bool intersected = Math3D.LineRectIntersection(out Vector3 intersection, Vector3.zero, targetPosition, _cornersRect, BorderOffset);
            if (intersected)
            {
                targetPosition = intersection;
            }

            if (intersected != _cachedIconsEnabled)
            {
                ActivateIcons(intersected);
            }

            if (!_cachedIconsEnabled)
            {
                return;
            }

            RootTransform.position = _canvas.PositionFromTransfToRectTransf(targetPosition, _canvas.worldCamera);
            Vector3 localPosition = RootTransform.localPosition;
            RootTransform.localPosition = new Vector3(localPosition.x, localPosition.y, 0f);
            float angle = (new Vector2(targetPosition.x, targetPosition.y) - Vector2.zero).Angle();
            RootTransform.rotation = Quaternion.Euler(0f, 0f, 360f - angle);
            OnUpdatePosition();
        }

        // PORTED_RVA: 0x531bc50
        protected virtual void OnLateUpdate()
        {
        }

        // PORTED_RVA: 0x531bc54
        protected virtual void OnUpdatePosition()
        {
        }

        // PORTED_RVA: 0x531bc58
        public FollowUiPointer()
        {
        }
    }
}
