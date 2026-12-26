using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Client.Game.Battle.Gui.MainUI.Dpad
{
    public class ActiveTransportModuleButtonController : UiButtonControllerBase
    {
        [SerializeField]
        private string _key;

        public override string KeyId => _key;

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }

        protected override void OnDown(PointerEventData eventData)
        {
            _buttonViewModel.CallDown();
        }

        protected override void OnUpdate()
        {
            _buttonViewModel.CallUpdate();
        }

        protected override void OnUp(PointerEventData eventData)
        {
            _buttonViewModel.CallUp();
        }

        public ActiveTransportModuleButtonController()
        {
        }
    }
}
