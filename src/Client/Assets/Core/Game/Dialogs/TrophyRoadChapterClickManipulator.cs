// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterClickManipulator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class TrophyRoadChapterClickManipulator : Manipulator
    {
        private const float ClickThresholdSeconds = 0.25f;
        private const int PrimaryButton = 0;

        private bool _isPressed;
        private bool _isDragging;
        private int _pointerId;
        private Vector2 _downPosition;
        private float _downTime;
        private float _sqrDragThreshold;

        public ITrophyRoadChapterClickHandler Handler { get; set; }

        // PORTED_RVA: 0x4d75d98
        public void Cancel()
        {
            _isPressed = false;
        }

        // PORTED_RVA: 0x4d75da0
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
        }

        // PORTED_RVA: 0x4d75f60
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            _isPressed = false;
        }

        // PORTED_RVA: 0x4d76128
        private void OnPointerDown(PointerDownEvent pointerEvent)
        {
            if (pointerEvent.button == PrimaryButton)
            {
                _isPressed = true;
                _isDragging = false;
                _pointerId = pointerEvent.pointerId;
                _downPosition = pointerEvent.position;
                _downTime = Time.unscaledTime;
                float dragThreshold = PanelDragThreshold.Get(target);
                _sqrDragThreshold = dragThreshold * dragThreshold;
            }
        }

        // PORTED_RVA: 0x4d761cc
        private void OnPointerMove(PointerMoveEvent pointerEvent)
        {
            if (_isPressed && !_isDragging && pointerEvent.pointerId == _pointerId)
            {
                Vector2 delta = (Vector2)pointerEvent.position - _downPosition;
                _isDragging = delta.sqrMagnitude >= _sqrDragThreshold;
            }
        }

        // PORTED_RVA: 0x4d76260
        private void OnPointerUp(PointerUpEvent pointerEvent)
        {
            if (_isPressed && pointerEvent.pointerId == _pointerId)
            {
                _isPressed = false;
                if (!_isDragging && Time.unscaledTime - _downTime <= ClickThresholdSeconds)
                {
                    Handler?.OnChapterClicked();
                }
            }
        }

        // PORTED_RVA: 0x4d71e8c
        public TrophyRoadChapterClickManipulator()
        {
        }
    }
}
