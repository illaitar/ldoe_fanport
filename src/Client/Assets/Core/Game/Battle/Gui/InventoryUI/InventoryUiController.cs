// PORTED_CLASS: Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController
namespace Assets.Core.Game.Battle.Gui.InventoryUI
{
    public class InventoryUiController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiContainer Container;
        public global::System.Action OnHide;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.IMainSceneController _sceneController;

        // PORTED_RVA: 0x4ca3038
        // PORTED_RVA: 0x4ca3040
        public global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel InventoryViewModel { get; private set; }

        // PORTED_RVA: 0x4ca3048
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController battleController)
        {
            _manager = manager;
            _sceneController = battleController;
            InventoryViewModel = _manager.InventoryViewModel;
            Container.BackpackSlotsController.Init(_manager, _manager.Player.Character.Inventories, InventoryViewModel, 25);
            Container.EquipSlotsController.Init(_manager, _manager.Player.Character.Equip, InventoryViewModel, 25);
            Container.CurrencyController.Init(_manager, "coins", "money", "");
            Container.CreatePanelModels(_manager.References.InventoryPanels);
            Container.CloseButton.onClick.AddListener(OnCloseButtonClick);
            int isPc = global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc ? 1 : 0;
            Container.BackpackPanelPlatformStateGroup.State = isPc;
            Container.LootPanelPlatformStateGroup.State = isPc;
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                foreach (global::Assets.Core.Game.Battle.InputModule.SingleShortcutTipController tipController in Container.ShortcutTipControllers)
                {
                    tipController.Init(_manager.InputController.InputSource);
                }
            }
            CallInited();
        }

        // PORTED_RVA: 0x4ca3418
        private void OnCloseButtonClick()
        {
            global::Assets.Core.Manager.CrashlyticsManager.CloseButtonClickLog(
                _manager.ModelView.DialogsModel.CurrentDialogId,
                _manager.ModelView.DialogsModel.CurrentOverlayDialogId);
        }

        // PORTED_RVA: 0x4ca34c4
        public global::Assets.Core.Models.InventoryModels.InventoryCell.TagInventoryCell GetWeaponCell()
        {
            return _sceneController.CharacterModelView.Model.TaggedEquip["weapon"];
        }

        // PORTED_RVA: 0x4ca358c
        public void HideTooltip()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4ca35b8
        public void Show()
        {
            _manager.Context.InputModel.StateMachine.SetState(global::Assets.Core.Game.Battle.InputModule.InputState.Inventory);
            foreach (global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> pair in InventoryViewModel.Slots)
            {
                pair.Value.Show();
            }
            InventoryViewModel.SetOpened();
        }

        // PORTED_RVA: 0x4ca38b4
        public void Hide()
        {
            _manager.Context.InputModel.StateMachine.SetPreviousState();
            foreach (global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> pair in InventoryViewModel.Slots)
            {
                pair.Value.Hide();
            }
            DestroyPanels();
            InventoryViewModel.SetHide();
            OnHide?.Invoke();
        }

        // PORTED_RVA: 0x4ca3bfc
        public void ShowWithBackpack()
        {
            Show();
            Container.InventoryUiGo.SetActive(true);
            Container.BackpackSlotsController.Container.Root.SetActive(true);
        }

        // PORTED_RVA: 0x4ca3c58
        public void HideWithBackpack()
        {
            Hide();
            HideTooltip();
            Container.InventoryUiGo.SetActive(false);
            Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ca3bcc
        private void DestroyPanels()
        {
            if (global::Assets.Core.Manager.SystemRequirementHelper.LowMemory())
            {
                Container.DestroyPanels();
            }
        }

        // PORTED_RVA: 0x4ca3cbc
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            Container.CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            HideTooltip();
            Container.BackpackSlotsController.Dispose();
            Container.EquipSlotsController.Dispose();
            Container.CurrencyController.Dispose();
            Container.DestroyPanels();
            ClearSubscription(Container.ChestPaintButton.Button);
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                foreach (global::Assets.Core.Game.Battle.InputModule.SingleShortcutTipController tipController in Container.ShortcutTipControllers)
                {
                    tipController.Dispose();
                }
            }
            _sceneController = null;
            CallDisposed();
        }

        // PORTED_RVA: 0x4ca3f44
        private void ClearSubscription(global::UnityEngine.UI.Button button)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.Invoke();
        }

        // PORTED_RVA: 0x4ca3f78
        public InventoryUiController()
        {
        }
    }
}
