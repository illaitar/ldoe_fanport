// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.UiSwithButtonController
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public abstract class UiSwithButtonController : UiButtonControllerBase
    {
        // PORTED_RVA: 0x4d0a9f8
        protected override void OnDown(PointerEventData eventData)
        {
            _buttonViewModel.CallDown();
        }

        // PORTED_RVA: 0x4d1040c
        protected override void OnUpdate()
        {
            _buttonViewModel.CallUpdate();
        }

        // PORTED_RVA: 0x4d05314
        protected override void OnCancel()
        {
            _buttonViewModel.CallCancel();
        }

        // PORTED_RVA: 0x4d0ab0c
        protected override void OnUp(PointerEventData eventData)
        {
            _buttonViewModel.CallUp();
        }

        // PORTED_RVA: 0x4d053c0
        protected UiSwithButtonController()
        {
        }
    }
}
