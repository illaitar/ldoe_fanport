// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionAimInput
using System;
using Assets.Core.Game.Battle.Touch;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public sealed class CompanionAimInput : IDisposable
    {
        private const float StickShare = 0.1f;
        private const float DragShare = 0.15f;
        private const float EdgeShare = 0.05f;
        private const int ClampSteps = 10;

        private readonly RectTransform _button;
        private readonly Camera _uiCamera;
        private bool _isEnabled;
        private bool _isTracking;
        private bool _isDragged;
        private int _finger;
        private Vector2 _start;
        private Vector2 _offset;

        // PORTED_RVA: 0x4d02064
        public bool IsTracking => _isTracking;

        // PORTED_RVA: 0x4d0206c
        public bool IsDragged => _isDragged;

        // PORTED_RVA: 0x4d009d0
        public Vector2 Stick
        {
            get
            {
                Vector2 stick = _offset / StickRadius;
                if (stick.sqrMagnitude > 1f)
                {
                    stick.Normalize();
                }
                return stick;
            }
        }

        // PORTED_RVA: 0x4d02074
        private static float StickRadius => Screen.height * StickShare;

        // PORTED_RVA: 0x4cff96c
        public CompanionAimInput(RectTransform button)
        {
            _button = button;
            Canvas canvas = button.GetComponentInParent<Canvas>();
            _uiCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;
            TouchController.OnSwipe += OnSwipe;
        }

        // PORTED_RVA: 0x4cffd88
        public void Begin()
        {
            _isEnabled = true;
            _isTracking = false;
            _isDragged = false;
            _offset = Vector2.zero;
        }

        // PORTED_RVA: 0x4d01d14
        public void End()
        {
            _isEnabled = false;
            _isTracking = false;
            _isDragged = false;
            _offset = Vector2.zero;
        }

        // PORTED_RVA: 0x4d01770
        public Vector3 GetPoint(Camera camera, Vector3 origin, float range)
        {
            Vector2 stick = Stick;
            if (stick.sqrMagnitude < Mathf.Epsilon)
            {
                return origin;
            }

            if (!TryGetGroundAxis(camera, origin, Vector2.right, out Vector3 rightAxis))
            {
                return origin;
            }

            if (!TryGetGroundAxis(camera, origin, Vector2.up, out Vector3 upAxis))
            {
                return origin;
            }

            float reachX = GetReach(camera, origin, stick.x >= 0f ? rightAxis : -rightAxis, range);
            float reachY = GetReach(camera, origin, stick.y >= 0f ? upAxis : -upAxis, range);
            Vector3 offset = rightAxis * (stick.x * reachX) + upAxis * (stick.y * reachY);
            if (offset.sqrMagnitude > range * range)
            {
                offset = offset.normalized * range;
            }

            return ClampToScreen(camera, origin, origin + offset);
        }

        // PORTED_RVA: 0x4d00b40
        public bool IsFingerOver(RectTransform rect)
        {
            if (!_isTracking || rect == null || !rect.gameObject.activeInHierarchy)
            {
                return false;
            }

            return RectTransformUtility.RectangleContainsScreenPoint(rect, _start + _offset, _uiCamera);
        }

        // PORTED_RVA: 0x4d00648
        public void Dispose()
        {
            TouchController.OnSwipe -= OnSwipe;
        }

        // PORTED_RVA: 0x4d02098
        private void Reset()
        {
            _isTracking = false;
            _isDragged = false;
            _offset = Vector2.zero;
        }

        // PORTED_RVA: 0x4d02684
        private void OnSwipe(TouchControllerGesture gesture)
        {
            if (!_isEnabled)
            {
                return;
            }

            if (!_isTracking)
            {
                if (!RectTransformUtility.RectangleContainsScreenPoint(_button, gesture.StartPosition, _uiCamera))
                {
                    return;
                }
            }
            else if (gesture.FingerId != _finger)
            {
                return;
            }

            _isTracking = true;
            _finger = gesture.FingerId;
            _start = gesture.StartPosition;
            _offset = gesture.Position - _start;
            _isDragged |= Stick.magnitude > DragShare;
        }

        // PORTED_RVA: 0x4d020ec
        private static bool TryGetGroundAxis(Camera camera, Vector3 origin, Vector2 screenAxis, out Vector3 axis)
        {
            axis = Vector3.zero;
            Vector3 screenOrigin = camera.WorldToScreenPoint(origin);
            Ray ray = camera.ScreenPointToRay(new Vector3(screenOrigin.x + screenAxis.x * StickRadius, screenOrigin.y + screenAxis.y * StickRadius, 0f));
            Plane ground = new Plane(Vector3.up, origin);
            if (!ground.Raycast(ray, out float enter))
            {
                return false;
            }

            Vector3 delta = ray.GetPoint(enter) - origin;
            delta.y = 0f;
            if (delta.sqrMagnitude < Mathf.Epsilon)
            {
                return false;
            }

            axis = delta.normalized;
            return true;
        }

        // PORTED_RVA: 0x4d024a8
        private static float GetReach(Camera camera, Vector3 origin, Vector3 axis, float range)
        {
            Vector3 clamped = ClampToScreen(camera, origin, origin + axis * range);
            return Vector3.Distance(origin, clamped);
        }

        // PORTED_RVA: 0x4d02568
        private static Vector3 ClampToScreen(Camera camera, Vector3 origin, Vector3 point)
        {
            if (IsOnScreen(camera, point))
            {
                return point;
            }

            float low = 0f;
            float high = 1f;
            for (int i = 0; i < ClampSteps; i++)
            {
                float mid = (low + high) * 0.5f;
                if (IsOnScreen(camera, Vector3.Lerp(origin, point, mid)))
                {
                    low = mid;
                }
                else
                {
                    high = mid;
                }
            }

            return Vector3.Lerp(origin, point, low);
        }

        // PORTED_RVA: 0x4d027d4
        private static bool IsOnScreen(Camera camera, Vector3 point)
        {
            float margin = Screen.height * EdgeShare;
            Vector3 screenPoint = camera.WorldToScreenPoint(point);
            return screenPoint.z > 0f
                && screenPoint.x >= margin
                && screenPoint.x <= Screen.width - margin
                && screenPoint.y >= margin
                && screenPoint.y <= Screen.height - margin;
        }
    }
}
