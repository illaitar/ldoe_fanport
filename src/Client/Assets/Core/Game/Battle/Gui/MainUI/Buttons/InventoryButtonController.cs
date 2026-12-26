// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.InventoryButtonController
using Assets.Core.Manager.ModelViews;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class InventoryButtonController : UiPushButtonController
    {
        // PORTED_RVA: 0x4d06fd8
        // PORTED_RVA: 0x4d06fe0
        public InventoryButtonContainer InventoryButtonContainer { get; private set; }

        // PORTED_RVA: 0x4d06fe8
        public override string KeyId => "inventory_button";

        // PORTED_RVA: 0x4d07028
        public override string InputActionId => "General/Inventory";

        // PORTED_RVA: 0x4d07068
        protected override void OnInit()
        {
            InventoryButtonContainer = (InventoryButtonContainer)Container;
        }

        // PORTED_RVA: 0x4d070f0
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("stats"));
        }

        // PORTED_RVA: 0x4d071ec
        protected override void OnUp(PointerEventData eventData)
        {
            base.OnUp(eventData);
            Manager.AnalyticsManager.InventaryButtonClick();
        }

        // PORTED_RVA: 0x4d07234
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d07238
        public InventoryButtonController()
        {
        }
    }
}
