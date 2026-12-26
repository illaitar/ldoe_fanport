// PORTED_CLASS: Assets.Core.Game.Dialogs.LongPressManipulator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class LongPressManipulator : Manipulator
    {
        public const long DefaultHoldMs = 300L;
        private readonly long _holdMs;
        private readonly TrickleDown _targetPhase;
        private readonly LongPressGesture _gesture = new LongPressGesture();
        private IVisualElementScheduledItem _holdTimer;
        private IVisualElementScheduledItem _shiftWatch;
        private Vector2 _activePosition;
        private VisualElement _trackedRoot;
        private int _pointerId;

        // PORTED_RVA: 0x4d3fdec
        // PORTED_RVA: 0x4d3fdf4
        public ILongPressHandler Handler { get; set; }

        // PORTED_RVA: 0x4d3fd64
        public LongPressManipulator(long holdMs = DefaultHoldMs, TrickleDown targetPhase = TrickleDown.NoTrickleDown)
        {
            _holdMs = holdMs;
            _targetPhase = targetPhase;
        }

        // PORTED_RVA: 0x4d3fdfc
        public void Cancel()
        {
            Release();
        }

        // PORTED_RVA: 0x4d3fee0
        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown, _targetPhase);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp, _targetPhase);
            target.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        // PORTED_RVA: 0x4d400a0
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown, _targetPhase);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp, _targetPhase);
            target.UnregisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
            Release();
        }

        // PORTED_RVA: 0x4d40268
        private void OnPointerDown(PointerDownEvent evt)
        {
            VisualElement root = target.panel?.visualTree;
            if (root == null)
            {
                return;
            }

            float dragThreshold = PanelDragThreshold.Get(target);
            if (!_gesture.TryBegin(evt.position, dragThreshold))
            {
                return;
            }

            _pointerId = evt.pointerId;
            StartTracking(root);
            _holdTimer = target.schedule.Execute(OnHoldElapsed).StartingIn(_holdMs);
        }

        // PORTED_RVA: 0x4d40884
        private void OnPointerMove(PointerMoveEvent evt)
        {
            if (evt.pointerId != _pointerId)
            {
                return;
            }

            if (_gesture.TryCancelByMove(evt.position))
            {
                StopHoldTimer();
                StopTracking();
            }
        }

        // PORTED_RVA: 0x4d40c24
        private void OnPointerUp(PointerUpEvent evt)
        {
            if (evt.pointerId != _pointerId)
            {
                return;
            }

            Release();
        }

        // PORTED_RVA: 0x4d40c88
        private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            if (evt.pointerId != _pointerId)
            {
                return;
            }

            Release();
        }

        // PORTED_RVA: 0x4d40cec
        private void OnPointerCancel(PointerCancelEvent evt)
        {
            if (evt.pointerId != _pointerId)
            {
                return;
            }

            Release();
        }

        // PORTED_RVA: 0x4d40d50
        private void OnDetachFromPanel(DetachFromPanelEvent evt)
        {
            Release();
        }

        // PORTED_RVA: 0x4d40d54
        private void OnHoldElapsed()
        {
            _holdTimer = null;
            if (!_gesture.TryActivate())
            {
                return;
            }

            _activePosition = target.worldBound.position;
            _shiftWatch = target.schedule.Execute(CheckShift).Every(0L);
            Handler?.OnLongPressStarted();
        }

        // PORTED_RVA: 0x4d40fec
        private void CheckShift()
        {
            if (_gesture.IsShiftBeyondThreshold(target.worldBound.position - _activePosition))
            {
                Release();
            }
        }

        // PORTED_RVA: 0x4d3fe00
        private void Release()
        {
            StopHoldTimer();
            StopShiftWatch();
            StopTracking();
            if (_gesture.TryRelease())
            {
                Handler?.OnLongPressEnded();
            }
        }

        // PORTED_RVA: 0x4d40660
        private void StartTracking(VisualElement root)
        {
            StopTracking();
            _trackedRoot = root;
            _trackedRoot.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            _trackedRoot.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            _trackedRoot.RegisterCallback<PointerCancelEvent>(OnPointerCancel, TrickleDown.TrickleDown);
            _trackedRoot.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut, TrickleDown.TrickleDown);
        }

        // PORTED_RVA: 0x4d409f0
        private void StopTracking()
        {
            if (_trackedRoot == null)
            {
                return;
            }

            _trackedRoot.UnregisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            _trackedRoot.UnregisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            _trackedRoot.UnregisterCallback<PointerCancelEvent>(OnPointerCancel, TrickleDown.TrickleDown);
            _trackedRoot.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut, TrickleDown.TrickleDown);
            _trackedRoot = null;
        }

        // PORTED_RVA: 0x4d410a8
        private void StopShiftWatch()
        {
            if (_shiftWatch == null)
            {
                return;
            }

            _shiftWatch.Pause();
            _shiftWatch = null;
        }

        // PORTED_RVA: 0x4d40934
        private void StopHoldTimer()
        {
            if (_holdTimer == null)
            {
                return;
            }

            _holdTimer.Pause();
            _holdTimer = null;
        }
    }
}
