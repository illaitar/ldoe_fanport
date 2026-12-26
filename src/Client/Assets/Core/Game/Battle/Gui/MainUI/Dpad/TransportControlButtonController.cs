// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.TransportControlButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class TransportControlButtonController : UiButtonControllerBase, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
    {
        [SerializeField]
        private string _key;

        [SerializeField]
        private string _inputActionId;

        public bool Pressed
        {
            // PORTED_RVA: 0x4ceac84
            get;
            // PORTED_RVA: 0x4ceac8c
            private set;
        }

        // PORTED_RVA: 0x4ceac94
        public override string KeyId => _key;

        // PORTED_RVA: 0x4ceac9c
        public override string InputActionId => _inputActionId;

        // PORTED_RVA: 0x4ceaca4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4ceaca8
        protected override void OnDown(PointerEventData eventData)
        {
            Pressed = true;
        }

        // PORTED_RVA: 0x4ceacb4
        protected override void OnCancel()
        {
            Pressed = false;
        }

        // PORTED_RVA: 0x4ceacbc
        protected override void OnUp(PointerEventData eventData)
        {
            Pressed = false;
        }

        // PORTED_RVA: 0x4ceacc4
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4ceacc8
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (eventData.pointerId != -100)
            {
                Pressed = true;
            }
        }

        // PORTED_RVA: 0x4ceacec
        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData.pointerId != -100)
            {
                Pressed = false;
            }
        }

        // PORTED_RVA: 0x4cead0c
        public void Reset()
        {
            Pressed = false;
        }

        // PORTED_RVA: 0x4cead14
        public TransportControlButtonController()
        {
        }
    }
}
