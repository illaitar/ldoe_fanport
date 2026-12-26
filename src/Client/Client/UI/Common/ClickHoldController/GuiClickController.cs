using System;
using Assets.Core.Game;
using UnityEngine.EventSystems;

namespace Client.UI.Common.ClickHoldController
{
    public class GuiClickController : ControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        private const float ClickThreshold = 0.25f;
        private const float HoldThreshold = 0.5f;

        private DateTime _tsClick;
        private bool _isPointerDown;
        private PointerEventData _lastPointerEvent;

        private event Action<PointerEventData, bool> OnTap = delegate { };
        private event Action<PointerEventData> OnClick = delegate { };
        private event Action<PointerEventData> OnHold = delegate { };

        public void OnPointerUp(PointerEventData eventData)
        {
            _isPointerDown = false;
            if (IsWasClick())
            {
                OnClick?.Invoke(eventData);
            }
            OnTap?.Invoke(eventData, false);
        }

        private bool IsWasClick()
        {
            if (_lastPointerEvent == null || _lastPointerEvent.dragging)
            {
                return false;
            }
            return (DateTime.Now - _tsClick).TotalSeconds <= ClickThreshold;
        }

        private bool IsWasHold()
        {
            if (_lastPointerEvent == null || _lastPointerEvent.dragging)
            {
                return false;
            }
            return (DateTime.Now - _tsClick).TotalSeconds >= HoldThreshold;
        }

        private void Update()
        {
            if (_isPointerDown && IsWasHold())
            {
                _isPointerDown = false;
                OnHold?.Invoke(_lastPointerEvent);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isPointerDown = true;
            _tsClick = DateTime.Now;
            _lastPointerEvent = eventData;
            OnTap?.Invoke(eventData, true);
        }

        public void AddOnTapAction(Action<PointerEventData, bool> action)
        {
            OnTap += action;
        }

        public void RemoveOnTapAction(Action<PointerEventData, bool> action)
        {
            OnTap -= action;
        }

        public void AddOnClickAction(Action<PointerEventData> action)
        {
            OnClick += action;
        }

        public void RemoveOnClickAction(Action<PointerEventData> action)
        {
            OnClick -= action;
        }

        public void AddOnHoldAction(Action<PointerEventData> action)
        {
            OnHold += action;
        }

        public void RemoveOnHoldAction(Action<PointerEventData> action)
        {
            OnHold -= action;
        }

        public override void Dispose()
        {
            OnTap = delegate { };
            OnClick = delegate { };
            OnHold = delegate { };
        }
    }
}
