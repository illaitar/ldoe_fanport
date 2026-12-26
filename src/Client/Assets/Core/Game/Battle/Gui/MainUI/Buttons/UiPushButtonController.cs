// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.UiPushButtonController
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public abstract class UiPushButtonController : UiButtonControllerBase
    {
        // PORTED_RVA: 0x4d044c0
        protected override void OnDown(PointerEventData eventData)
        {
            PushedState = true;
        }

        // PORTED_RVA: 0x4d04528
        protected override void OnUp(PointerEventData eventData)
        {
            PushedState = false;
        }

        // PORTED_RVA: 0x4d04580
        protected UiPushButtonController()
        {
        }
    }
}
