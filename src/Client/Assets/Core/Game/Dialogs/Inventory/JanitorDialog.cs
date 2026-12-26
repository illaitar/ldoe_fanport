// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.JanitorDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class JanitorDialog : global::Assets.Core.Game.Dialogs.DialogController, global::UnityEngine.EventSystems.ICancelHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.ISubmitHandler
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController InventoryUiController;
        private global::Assets.Core.Game.Dialogs.Inventory.Containers.JanitorContainer _container;
        private global::Assets.Core.Game.Dialogs.Inventory.Trader.JanitorDialogInfoController _dialogInfoController;

        public override string DialogId
        {
            // PORTED_RVA: 0x5068c04
            get => "janitor";
        }

        // PORTED_RVA: 0x5068c44
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5068c48
        protected override global::UnityEngine.GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5068c60
        protected override void OnShow()
        {
            var contentView = Manager.References.ContentViews[GetParam<string>("janitor_dialog_content_view")];
            var desc = new global::Assets.Core.Game.Dialogs.Inventory.JanitorDialogViewDescription(contentView.ParamsNode);
            var traderModel = Manager.Player.PlayerTraderModels.GetTrader(desc.TraderName);
            _container = InventoryUiController.Container.Get<global::Assets.Core.Game.Dialogs.Inventory.Containers.JanitorContainer>("janitor");
            _dialogInfoController = new global::Assets.Core.Game.Dialogs.Inventory.Trader.JanitorDialogInfoController(Manager, traderModel, SceneController, InventoryUiController, UiController, desc, _container);
            _dialogInfoController.Activate();
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(desc.TitleIcon);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            Attach();
        }

        // PORTED_RVA: 0x5068f4c
        private void Attach()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x5068fec
        protected override void OnHide()
        {
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x5069098
        private void InnerDispose()
        {
            Detach();
            if (_dialogInfoController != null)
            {
                _dialogInfoController.Deactivate();
            }
            _container = null;
        }

        // PORTED_RVA: 0x50690c8
        public void OnCancel(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x50690d0
        public void OnSubmit(global::UnityEngine.EventSystems.BaseEventData eventData)
        {
            if (_container != null)
            {
                _container.BuyController.OnTradeButtonClick();
            }
        }

        // PORTED_RVA: 0x5069158
        protected override void OnNativeReturn()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5069160
        private void Detach()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x5069200
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5069204
        public JanitorDialog()
        {
        }
    }
}
