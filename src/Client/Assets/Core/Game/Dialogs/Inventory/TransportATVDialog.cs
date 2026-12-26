// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TransportATVDialog
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TransportATVDialog : TransportDialogBase
    {
        private TransportATVContainer _atvContainer;
        private AtvDragBoxesStorageController _dragBoxesStorageController;

        public override string DialogId
        {
            // PORTED_RVA: 0x5081010
            get => "transport_atv";
        }

        // PORTED_RVA: 0x5081050
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x50810ac
        private void InnerDispose()
        {
            DetachStateButtons();
            if (_dragBoxesStorageController != null)
            {
                _dragBoxesStorageController.Deactivate();
            }
        }

        // PORTED_RVA: 0x5081218
        protected override void OnShow()
        {
            base.OnShow();
            int tabsState = GetParam<int>("inventory_tabs_state");
            string converterId = DialogDescription.Params.GetString("reputation_converter_id");
            string iconId = DialogDescription.Params.GetString("reputation_icon_id");
            int repState = DialogDescription.Params.GetInt("rewards_reputation_state", 1);
            DragBoxRewardViewSettings settings = new DragBoxRewardViewSettings(converterId, iconId, repState);
            _atvContainer = (TransportATVContainer)_container;
            _dragBoxesStorageController = new AtvDragBoxesStorageController(Manager, _transportModel, _battleController, _atvContainer, settings, OnCloseClick);
            _dragBoxesStorageController.Activate();
            SetDefaultTab(tabsState);
            AttachStateButtons();
        }

        // PORTED_RVA: 0x50823ec
        private void SetDefaultTab(int tabsState)
        {
            if (tabsState == 1)
            {
                OnEquipmentButtonClicked();
                return;
            }
            OnDragBoxesButtonClicked();
        }

        // PORTED_RVA: 0x508262c
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x50823fc
        private void AttachStateButtons()
        {
            _atvContainer.DragBoxesButton.onClick.AddListener(OnDragBoxesButtonClicked);
            _atvContainer.EquipmentButton.onClick.AddListener(OnEquipmentButtonClicked);
        }

        // PORTED_RVA: 0x50810d4
        private void DetachStateButtons()
        {
            if (_atvContainer == null)
            {
                return;
            }
            _atvContainer.DragBoxesButton.onClick.RemoveListener(OnDragBoxesButtonClicked);
            _atvContainer.EquipmentButton.onClick.RemoveListener(OnEquipmentButtonClicked);
        }

        // PORTED_RVA: 0x50824f4
        private void OnEquipmentButtonClicked()
        {
            _atvContainer.InventoryState.State = 1;
            InventoryUiController.Container.TakeAllButton.SetActive(true);
            InventoryUiController.Container.MergeButton.SetActive(true);
            InventoryUiController.Container.PutAllButton.SetActive(true);
        }

        // PORTED_RVA: 0x5082590
        private void OnDragBoxesButtonClicked()
        {
            _atvContainer.InventoryState.State = 0;
            InventoryUiController.Container.TakeAllButton.SetActive(false);
            InventoryUiController.Container.MergeButton.SetActive(false);
            InventoryUiController.Container.PutAllButton.SetActive(false);
        }

        // PORTED_RVA: 0x50829a0
        protected override string GetStatsDialogId()
        {
            return "atv_mods_stats";
        }

        // PORTED_RVA: 0x50829e0
        public TransportATVDialog()
        {
        }
    }
}
