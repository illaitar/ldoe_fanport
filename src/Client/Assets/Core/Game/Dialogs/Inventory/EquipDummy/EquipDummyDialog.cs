// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipDummy.EquipDummyDialog
using System;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.EquipDummy
{
    public class EquipDummyDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private EquipDummyContainer _container;
        private DummyBuilding _dummyBuilding;
        private int _currentPoseIndex;
        private EquipDummyDialogViewDescription _view;
        private InventoryButtonsHandler _buttonsHandler;
        private Sprite _hatIcon;
        private Sprite _pantsIcon;
        private Sprite _torsoIcon;
        private const string CanNotUseString = "wave_event_npc_can_not_equip_stack";

        // PORTED_RVA: 0x50eaaa0
        public override string DialogId => "equip_dummy";

        // PORTED_RVA: 0x50eaae0
        protected override void OnInit()
        {
            _view = new EquipDummyDialogViewDescription(DialogDescription);
        }

        // PORTED_RVA: 0x50eafb8
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50eafd0
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<EquipDummyContainer>("equip_dummy");
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);
            AttachExit();
            _hatIcon = _container.HatCellController.Container.Icon.sprite;
            _pantsIcon = _container.PantsCellController.Container.Icon.sprite;
            _torsoIcon = _container.TorsoCellController.Container.Icon.sprite;
            _container.PantsCellController.Container.Icon.sprite = _torsoIcon;
            _container.HatCellController.Container.Icon.sprite = _pantsIcon;
            _container.TorsoCellController.Container.Icon.sprite = _hatIcon;
            _container.PantsCellController.Container.IconDefaultSprite = _torsoIcon;
            _container.HatCellController.Container.IconDefaultSprite = _pantsIcon;
            _container.TorsoCellController.Container.IconDefaultSprite = _hatIcon;
            _dummyBuilding = GetParam<DummyBuilding>("building");
            var inventories = _dummyBuilding.Inventories;
            var inventoriesParams = new InventoryButtonsHandlerLootInventoriesParams(inventories);
            _container.DummyEquip.Init(Manager, inventories, InventoryUiController.InventoryViewModel, 25);
            _buttonsHandler = new InventoryButtonsHandler(
                Manager,
                DialogsController.SceneController,
                InventoryUiController,
                inventoriesParams,
                true,
                string.Empty);
            _buttonsHandler.SetIgnoredStackIds(new[] { "minigun", "bow_simple" });
            Attach();
            _currentPoseIndex = _view.PosesOrder[_dummyBuilding.Pose];
            UpdateGenderButtons();
            UpdatePoseText();
            ShowPanels();
            _container.TitleImage.sprite = Manager.LoadManager.GetSprite(_view.Sprite);
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(_view.Name);
        }

        // PORTED_RVA: 0x50eb5f8
        private void AttachExit()
        {
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
        }

        // PORTED_RVA: 0x50ebb90
        private void DetachExit()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
        }

        // PORTED_RVA: 0x50eba10
        private void ShowPanels()
        {
            _container.Root.SetSafeActive(true);
            _container.DummyEquip.Container.Root.SetSafeActive(DialogsController.SceneController.IsHome);
            _container.BackpackSlotGo.SetSafeActive(true);
            _container.QuickSlotGo.SetSafeActive(false);
            _container.ToolsPanelGo.SetSafeActive(false);
            _container.IntroduceLabelGo.SetSafeActive(false);
            _container.WeaponSlotGo.SetSafeActive(false);
            _container.ButtonsPanel.SetSafeActive(true);
        }

        // PORTED_RVA: 0x50ebc30
        private void OnCellIgnored(IInventoryCell inventoryCell)
        {
            UiNotifyHudController hud = Manager.CacheManager.Take<UiNotifyHudController>(global::Assets.Core.Manager.CacheType.Object, "ui_hud");
            hud.Init(Manager);
            hud.transform.position = InventoryUiController.InventoryViewModel.Slots[inventoryCell].transform.position;
            hud.Show(LocalizationManager.GetTermTranslation(CanNotUseString), 26, 0f, 1.5f, NotifyHudType.Bad);
        }

        // PORTED_RVA: 0x50eb934
        private void UpdatePoseText()
        {
            _container.PoseNameText.text = LocalizationManager.GetTermTranslation(_view.DummyPoseViewDescriptions[_currentPoseIndex].Name);
        }

        // PORTED_RVA: 0x50eb8bc
        private void UpdateGenderButtons()
        {
            _container.MaleButton.Button.interactable = _dummyBuilding.Gender == 1;
            _container.FemaleButton.Button.interactable = _dummyBuilding.Gender == 0;
        }

        // PORTED_RVA: 0x50eb698
        private void Attach()
        {
            _container.MaleButton.Button.onClick.AddListener(OnMaleButtonPressed);
            _container.FemaleButton.Button.onClick.AddListener(OnFemaleButtonPressed);
            _container.NextPoseButton.Button.onClick.AddListener(OnNextPoseButtonPressed);
            _container.PrevPoseButton.Button.onClick.AddListener(OnPrevPoseButtonPressed);
            _buttonsHandler.CellIgnored += OnCellIgnored;
        }

        // PORTED_RVA: 0x50ebe10
        private void Detach()
        {
            _container.MaleButton.Button.onClick.RemoveListener(OnMaleButtonPressed);
            _container.FemaleButton.Button.onClick.RemoveListener(OnFemaleButtonPressed);
            _container.NextPoseButton.Button.onClick.RemoveListener(OnNextPoseButtonPressed);
            _container.PrevPoseButton.Button.onClick.RemoveListener(OnPrevPoseButtonPressed);
            _buttonsHandler.CellIgnored -= OnCellIgnored;
        }

        // PORTED_RVA: 0x50ec034
        private void OnPrevPoseButtonPressed()
        {
            _currentPoseIndex--;
            if (_currentPoseIndex < 0)
            {
                _currentPoseIndex = _view.PosesOrder.Count - 1;
            }
            SetDummyPose();
            UpdatePoseText();
        }

        // PORTED_RVA: 0x50ec0b4
        private void SetDummyPose()
        {
            _dummyBuilding.SetPose(_view.DummyPoseViewDescriptions[_currentPoseIndex].Index);
        }

        // PORTED_RVA: 0x50ec12c
        private void OnNextPoseButtonPressed()
        {
            _currentPoseIndex++;
            if (_currentPoseIndex > _view.PosesOrder.Count - 1)
            {
                _currentPoseIndex = 0;
            }
            SetDummyPose();
            UpdatePoseText();
        }

        // PORTED_RVA: 0x50ec1b0
        private void OnFemaleButtonPressed()
        {
            _dummyBuilding.SetGender(1);
            UpdateGenderButtons();
        }

        // PORTED_RVA: 0x50ec1dc
        private void OnMaleButtonPressed()
        {
            _dummyBuilding.SetGender(0);
            UpdateGenderButtons();
        }

        // PORTED_RVA: 0x50ec208
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50ec210
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50ec218
        protected override void OnHide()
        {
            _buttonsHandler.Dispose();
            Detach();
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            HidePanels();
            DetachExit();
            _container.DummyEquip.Dispose();
            _container.HatCellController.Container.Icon.sprite = _hatIcon;
            _container.PantsCellController.Container.Icon.sprite = _pantsIcon;
            _container.TorsoCellController.Container.Icon.sprite = _torsoIcon;
            _container.HatCellController.Container.IconDefaultSprite = _hatIcon;
            _container.PantsCellController.Container.IconDefaultSprite = _pantsIcon;
            _container.TorsoCellController.Container.IconDefaultSprite = _torsoIcon;
            InventoryUiController.HideTooltip();
        }

        // PORTED_RVA: 0x50ec4d4
        private void HidePanels()
        {
            _container.Root.SetSafeActive(false);
            _container.DummyEquip.Container.Root.SetSafeActive(false);
            _container.BackpackSlotGo.SetSafeActive(false);
            _container.QuickSlotGo.SetSafeActive(true);
            _container.ToolsPanelGo.SetSafeActive(true);
            _container.IntroduceLabelGo.SetSafeActive(true);
            _container.WeaponSlotGo.SetSafeActive(true);
            _container.ButtonsPanel.SetSafeActive(false);
        }

        // PORTED_RVA: 0x50ec5b4
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x50ec5b8
        public EquipDummyDialog()
        {
        }
    }
}
