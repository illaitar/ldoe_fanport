// PORTED_CLASS: Assets.Core.Game.Dialogs.MouseDragScrollManipulator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class MouseDragScrollManipulator : Manipulator
    {
        private ScrollView _scrollView;
        private bool _isTouchScrolling;
        private bool _isPressed;
        private bool _isScrolling;
        private Vector2 _downPosition;
        private Vector2 _lastPosition;
        private float _sqrDragThreshold;
        private VisualElement _hooked;
        private readonly EventCallback<PointerMoveEvent> _hookedMoveCallback;
        private readonly EventCallback<PointerUpEvent> _hookedUpCallback;

        // PORTED_RVA: 0x4d41250
        private VisualElement CaptureElement => _isTouchScrolling ? _scrollView.contentContainer : target;

        // PORTED_RVA: 0x4d41164
        public MouseDragScrollManipulator()
        {
            _hookedMoveCallback = OnPointerMove;
            _hookedUpCallback = OnPointerUp;
        }

        // PORTED_RVA: 0x4d41280
        protected override void RegisterCallbacksOnTarget()
        {
            _scrollView = target as ScrollView;
            _isTouchScrolling = ScrollViewTouchScrolling.IsAvailable;
            target.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            target.RegisterCallback<PointerCaptureEvent>(OnPointerCapture);
            target.RegisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            target.RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        }

        // PORTED_RVA: 0x4d41680
        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp, TrickleDown.TrickleDown);
            target.UnregisterCallback<PointerCaptureEvent>(OnPointerCapture);
            target.UnregisterCallback<PointerCaptureOutEvent>(OnPointerCaptureOut);
            target.UnregisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
            Release();
        }

        // PORTED_RVA: 0x4d41ae4
        private void OnPointerDown(PointerDownEvent pointerEvent)
        {
            if (pointerEvent.pointerType != UnityEngine.UIElements.PointerType.mouse)
            {
                return;
            }

            Release();
            _isPressed = true;
            _downPosition = pointerEvent.position;
            _lastPosition = pointerEvent.position;

            if (!_isTouchScrolling)
            {
                float threshold = PanelDragThreshold.Get(target);
                _sqrDragThreshold = threshold * threshold;
                if (_scrollView != null)
                {
                    ScrollViewInertia.Stop(_scrollView);
                }

                return;
            }

            _sqrDragThreshold = ScrollViewTouchScrolling.ThresholdSquared;
            if (ScrollViewTouchScrolling.Begin(_scrollView, _downPosition))
            {
                StartScrolling(pointerEvent.pointerId);
                pointerEvent.StopPropagation();
            }
        }

        // PORTED_RVA: 0x4d41cbc
        private void OnPointerMove(PointerMoveEvent pointerEvent)
        {
            if (!_isPressed || pointerEvent.pointerType != UnityEngine.UIElements.PointerType.mouse)
            {
                return;
            }

            if (pointerEvent.pressedButtons == 0)
            {
                Release();
                return;
            }

            Vector2 position = pointerEvent.position;
            if (!_isScrolling)
            {
                Vector2 drag = position - _downPosition;
                if (MaskByMode(drag).sqrMagnitude < _sqrDragThreshold)
                {
                    return;
                }

                if (IsAcrossScrollAxis(drag))
                {
                    _isPressed = false;
                    return;
                }
            }

            bool moved = _isTouchScrolling
                ? ScrollViewTouchScrolling.Move(_scrollView, position)
                : ApplyDelta(MaskByMode(position - _lastPosition));

            _lastPosition = position;
            if (!_isScrolling)
            {
                if (!moved)
                {
                    return;
                }

                StartScrolling(pointerEvent.pointerId);
            }

            pointerEvent.StopPropagation();
        }

        // PORTED_RVA: 0x4d42024
        private void OnPointerUp(PointerUpEvent pointerEvent)
        {
            if (pointerEvent.pointerType != UnityEngine.UIElements.PointerType.mouse)
            {
                return;
            }

            Release();
        }

        // PORTED_RVA: 0x4d420bc
        private void OnPointerCapture(PointerCaptureEvent captureEvent)
        {
            if (!_isPressed || _isScrolling || captureEvent.pointerId != PointerId.mousePointerId)
            {
                return;
            }

            if (captureEvent.target == target || captureEvent.target == _scrollView.contentContainer)
            {
                return;
            }

            Hook(captureEvent.target as VisualElement);
        }

        // PORTED_RVA: 0x4d422cc
        private void OnPointerCaptureOut(PointerCaptureOutEvent captureEvent)
        {
            if (_isScrolling && captureEvent.target == CaptureElement)
            {
                Release();
                return;
            }

            if (!_isScrolling && captureEvent.target == _hooked)
            {
                Unhook();
            }
        }

        // PORTED_RVA: 0x4d42404
        private void OnDetachFromPanel(DetachFromPanelEvent detachEvent)
        {
            Release();
        }

        // PORTED_RVA: 0x4d41c58
        private void StartScrolling(int pointerId)
        {
            _isScrolling = true;
            VisualElement captureElement = CaptureElement;
            captureElement.CapturePointer(pointerId);
            if (captureElement == target)
            {
                Unhook();
                return;
            }

            Hook(captureElement);
        }

        // PORTED_RVA: 0x4d419d4
        private void Release()
        {
            Unhook();
            if (_isScrolling)
            {
                if (!_isTouchScrolling)
                {
                    if (target.HasPointerCapture(PointerId.mousePointerId))
                    {
                        target.ReleasePointer(PointerId.mousePointerId);
                    }
                }
                else
                {
                    ScrollViewTouchScrolling.Release(_scrollView, PointerId.mousePointerId);
                }
            }

            _isPressed = false;
            _isScrolling = false;
        }

        // PORTED_RVA: 0x4d42218
        private void Hook(VisualElement element)
        {
            Unhook();
            if (element == null)
            {
                return;
            }

            _hooked = element;
            _hooked.RegisterCallback(_hookedMoveCallback);
            _hooked.RegisterCallback(_hookedUpCallback);
        }

        // PORTED_RVA: 0x4d42360
        private void Unhook()
        {
            if (_hooked == null)
            {
                return;
            }

            _hooked.UnregisterCallback(_hookedMoveCallback);
            _hooked.UnregisterCallback(_hookedUpCallback);
            _hooked = null;
        }

        // PORTED_RVA: 0x4d41ec4
        private bool IsAcrossScrollAxis(Vector2 drag)
        {
            ScrollViewMode mode = _scrollView.mode;
            if (mode == ScrollViewMode.Vertical)
            {
                return Mathf.Abs(drag.x) > Mathf.Abs(drag.y);
            }

            if (mode == ScrollViewMode.Horizontal)
            {
                return Mathf.Abs(drag.y) > Mathf.Abs(drag.x);
            }

            return false;
        }

        // PORTED_RVA: 0x4d41e94
        private Vector2 MaskByMode(Vector2 delta)
        {
            ScrollViewMode mode = _scrollView.mode;
            if (mode == ScrollViewMode.Vertical)
            {
                return new Vector2(0f, delta.y);
            }

            if (mode == ScrollViewMode.Horizontal)
            {
                return new Vector2(delta.x, 0f);
            }

            return delta;
        }

        // PORTED_RVA: 0x4d41f10
        private bool ApplyDelta(Vector2 delta)
        {
            if ((delta - Vector2.zero).sqrMagnitude < 1e-10f)
            {
                return false;
            }

            Vector2 prev = _scrollView.scrollOffset;
            float scale = GetContentScale();
            _scrollView.scrollOffset = ClampToContent(prev - delta / scale);
            return (_scrollView.scrollOffset - prev).sqrMagnitude >= 1e-10f;
        }

        // PORTED_RVA: 0x4d42548
        private Vector2 ClampToContent(Vector2 offset)
        {
            Rect viewportRect = _scrollView.contentViewport.layout;
            Rect contentRect = _scrollView.contentContainer.layout;
            float maxX = Mathf.Max(0f, contentRect.width - viewportRect.width);
            float maxY = Mathf.Max(0f, contentRect.height - viewportRect.height);
            return new Vector2(Mathf.Clamp(offset.x, 0f, maxX), Mathf.Clamp(offset.y, 0f, maxY));
        }

        // PORTED_RVA: 0x4d42408
        private float GetContentScale()
        {
            float scale = _scrollView.contentContainer.resolvedStyle.scale.value.x;
            return Mathf.Approximately(scale, 0f) ? 1f : scale;
        }
    }
}
