// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.LongClickableItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
    public class LongClickableItem : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler, global::UnityEngine.EventSystems.ICancelHandler
    {
        public enum StateEnum
        {
            NOT_PRESSING = 0,
            PRESSING_WAITING_FOR_LONG_CLICK = 1,
            PRESSING_AFTER_LONG_CLICK = 2,
        }

        public interface IItemLongClickListener
        {
            void OnItemLongClicked(global::Com.ForbiddenByte.OSA.Util.LongClickableItem longClickedItem);
        }

        public float longClickTime = 0.7f;
        public global::Com.ForbiddenByte.OSA.Util.LongClickableItem.IItemLongClickListener longClickListener;
        private float _PressedTime;
        private global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum _State;

        // PORTED_RVA: 0x903af48
        public global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum State
        {
            get => _State;
        }

        // PORTED_RVA: 0x903af50
        private void Update()
        {
            if (_State == global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum.PRESSING_WAITING_FOR_LONG_CLICK
                && global::UnityEngine.Time.unscaledTime - _PressedTime >= longClickTime)
            {
                _State = global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum.PRESSING_AFTER_LONG_CLICK;
                if (longClickListener != null)
                    longClickListener.OnItemLongClicked(this);
            }
        }

        // PORTED_RVA: 0x903b02c
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
            {
                _State = global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum.PRESSING_WAITING_FOR_LONG_CLICK;
                _PressedTime = global::UnityEngine.Time.unscaledTime;
            }
        }

        // PORTED_RVA: 0x903b060
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (eventData.button == global::UnityEngine.EventSystems.PointerEventData.InputButton.Left)
                _State = global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum.NOT_PRESSING;
        }

        // PORTED_RVA: 0x903b080
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            _State = global::Com.ForbiddenByte.OSA.Util.LongClickableItem.StateEnum.NOT_PRESSING;
        }

        // PORTED_RVA: 0x903b088
        public LongClickableItem()
        {
        }
    }
}
