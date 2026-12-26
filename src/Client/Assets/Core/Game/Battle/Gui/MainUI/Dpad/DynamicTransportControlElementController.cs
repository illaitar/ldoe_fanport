// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.DynamicTransportControlElementController
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class DynamicTransportControlElementController : ControllerBase
    {
        public TransportAxisContainer Container;
        private GameManager _gameManager;
        private IDpadProducer _dpadProducer;
        private int _gestureId;
        private Vector2Int _state;
        private Vector2 _startShift;
        private Vector2 _originPosition;
        private EventsInfo _posEventsInfo;
        private EventsInfo _negEventsInfo;

        // PORTED_RVA: 0x4ce7fc0
        public Vector2Int State => _state;

        // PORTED_RVA: 0x4ce7fc8
        public void Init(GameManager manager, IDpadProducer producer)
        {
            _dpadProducer = producer;
            _gameManager = manager;
            TouchController.OnSwipeStart += OnSwipeStart;
            TouchController.OnSwipe += OnSwipe;
            TouchController.OnSwipeEnd += OnSwipeEnd;

            _posEventsInfo = _gameManager.InputController.InputSource.GetBindingInfo(Container.PositiveInput).EventsInfo;
            if (_posEventsInfo != null)
            {
                _posEventsInfo.ButtonDownEventSource.Callback += OnPositiveDown;
                _posEventsInfo.ButtonUpEventSource.Callback += OnPositiveUp;
                _posEventsInfo.ButtonCanceledEventSource.Callback += OnPositiveUp;
            }

            _negEventsInfo = _gameManager.InputController.InputSource.GetBindingInfo(Container.NegativeInput).EventsInfo;
            if (_negEventsInfo != null)
            {
                _negEventsInfo.ButtonDownEventSource.Callback += OnNegativeDown;
                _negEventsInfo.ButtonUpEventSource.Callback += OnNegativeUp;
                _negEventsInfo.ButtonCanceledEventSource.Callback += OnNegativeUp;
            }

            _originPosition = Container.Transform.anchoredPosition;
            _gestureId = -2;
            _state = Vector2Int.zero;
        }

        // PORTED_RVA: 0x4ce83a4
        private void OnNegativeUp(PointerEventData data)
        {
            _state = Vector2Int.zero;
        }

        // PORTED_RVA: 0x4ce83ac
        private void OnNegativeDown(PointerEventData data)
        {
            _state = new Vector2Int((int)-Container.Axes.x, (int)-Container.Axes.y);
        }

        // PORTED_RVA: 0x4ce8400
        private void OnPositiveUp(PointerEventData data)
        {
            _state = Vector2Int.zero;
        }

        // PORTED_RVA: 0x4ce8408
        private void OnPositiveDown(PointerEventData data)
        {
            _state = new Vector2Int((int)Container.Axes.x, (int)Container.Axes.y);
        }

        // PORTED_RVA: 0x4ce8454
        private void OnSwipeEnd(TouchControllerGesture gesture)
        {
            if (_gestureId == -2 || _gestureId != gesture.FingerId)
            {
                return;
            }

            _state = Vector2Int.zero;
            _gestureId = -2;
            Container.Transform.anchoredPosition = _originPosition;
        }

        // PORTED_RVA: 0x4ce84ac
        private void OnSwipe(TouchControllerGesture gesture)
        {
            if (_gestureId == -2 || _gestureId != gesture.FingerId)
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)Container.Transform.parent,
                gesture.Position,
                Container.UICamera,
                out Vector2 localPoint);
            Container.Transform.localPosition = localPoint;

            Vector2 offset = Vector2.Scale(gesture.Position - gesture.StartPosition, Container.Axes);
            if (offset.magnitude < 15f)
            {
                _state = Vector2Int.zero;
                return;
            }

            int x = Mathf.Abs(Container.Axes.x) > 0.01f
                ? (int)Mathf.Sign(gesture.Position.x - gesture.StartPosition.x) * (int)Container.Axes.x
                : 0;
            int y = Mathf.Abs(Container.Axes.y) > 0.01f
                ? (int)Mathf.Sign(gesture.Position.y - gesture.StartPosition.y) * (int)Container.Axes.y
                : 0;
            _state = new Vector2Int(x, y);
        }

        // PORTED_RVA: 0x4ce879c
        private void OnSwipeStart(TouchControllerGesture gesture)
        {
            if (_gestureId != -2)
            {
                return;
            }

            if (!RectTransformUtility.RectangleContainsScreenPoint(Container.ReactionZone, gesture.StartPosition, Container.UICamera))
            {
                return;
            }

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                (RectTransform)Container.Transform.parent,
                gesture.StartPosition,
                Container.UICamera,
                out _startShift);
            _gestureId = gesture.FingerId;
        }

        // PORTED_RVA: 0x4ce88ec
        public override void Dispose()
        {
            TouchController.OnSwipeStart -= OnSwipeStart;
            TouchController.OnSwipe -= OnSwipe;
            TouchController.OnSwipeEnd -= OnSwipeEnd;

            if (_posEventsInfo != null)
            {
                _posEventsInfo.ButtonDownEventSource.Callback -= OnPositiveDown;
                _posEventsInfo.ButtonUpEventSource.Callback -= OnPositiveUp;
                _posEventsInfo.ButtonCanceledEventSource.Callback -= OnPositiveUp;
            }

            if (_negEventsInfo != null)
            {
                _negEventsInfo.ButtonDownEventSource.Callback -= OnNegativeDown;
                _negEventsInfo.ButtonUpEventSource.Callback -= OnNegativeUp;
                _negEventsInfo.ButtonCanceledEventSource.Callback -= OnNegativeUp;
            }
        }

        // PORTED_RVA: 0x4ce8bf4
        public DynamicTransportControlElementController()
        {
            _gestureId = -1;
        }
    }
}
