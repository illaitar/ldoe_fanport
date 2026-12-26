// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.ShopButtonController
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grade;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class ShopButtonController : ControllerBase
    {
        [SerializeField]
        private ShopButtonContainer _container;

        private GameManager _manager;
        private BattleController _battleController;
        private IBuilderModel _builderModel;
        private ShopButtonDescription _shopButtonDescription;
        private Selection<BuilderUiTabControllerBase> _selectedTab;
        private Selection<BaseBuilderItemController> _selectedBuilderItem;

        // PORTED_RVA: 0x4caa98c
        public void Init(GameManager manager, BattleController battleController, Selection<BuilderUiTabControllerBase> tab)
        {
            _manager = manager;
            _battleController = battleController;
            _builderModel = battleController.Location.BuilderModel;
            _selectedTab = tab;
        }

        // PORTED_RVA: 0x4caa9f0
        public void Show()
        {
            Attach();
        }

        // PORTED_RVA: 0x4caac78
        public void Hide()
        {
            Detach();
        }

        // PORTED_RVA: 0x4caa9f4
        private void Attach()
        {
            _builderModel.OnAddFurnitureBuilding += OnAddFurniture;
            _builderModel.OnAddGradeBuildingWithDescription += OnAddGradeBuilding;
            _selectedTab.Selected += OnTabChanged;
            _container.ShopButton.onClick.AddListener(OnButtonClick);
        }

        // PORTED_RVA: 0x4caac7c
        private void Detach()
        {
            _builderModel.OnAddFurnitureBuilding -= OnAddFurniture;
            _builderModel.OnAddGradeBuildingWithDescription -= OnAddGradeBuilding;
            _selectedTab.Selected -= OnTabChanged;
            _container.ShopButton.onClick.RemoveListener(OnButtonClick);
            ClearCurrentItem();
        }

        // PORTED_RVA: 0x4caafbc
        private void OnTabChanged(Selection<BuilderUiTabControllerBase> self, BuilderUiTabControllerBase olditem, BuilderUiTabControllerBase newitem)
        {
            _selectedBuilderItem = null;
            _shopButtonDescription = newitem.Description.ShopButtonDescription;
            UpdateShopButton(_shopButtonDescription);
        }

        // PORTED_RVA: 0x4cab0bc
        private void OnItemSelected(Selection<BaseBuilderItemController> self, BaseBuilderItemController oldItem, BaseBuilderItemController newItem)
        {
            UpdateShopButtonItem();
        }

        // PORTED_RVA: 0x4cab0e0
        private void OnAddFurniture(IFurnitureBuilding obj)
        {
            UpdateShopButtonItem();
        }

        // PORTED_RVA: 0x4cab0e4
        private void OnAddGradeBuilding(IGradeDescription obj)
        {
            UpdateShopButtonItem();
        }

        // PORTED_RVA: 0x4cab0c0
        private void UpdateShopButtonItem()
        {
            if (_shopButtonDescription.ShowShopButton)
            {
                SetIcon(_shopButtonDescription);
            }
        }

        // PORTED_RVA: 0x4cab0a0
        private void UpdateShopButton(ShopButtonDescription description)
        {
            if (description.ShowShopButton)
            {
                ShowShopButton(description);
            }
            else
            {
                HideShopButton();
            }
        }

        // PORTED_RVA: 0x4cab26c
        private void ShowShopButton(ShopButtonDescription description)
        {
            _container.SetActive(true);
            _container.SetText(LocalizationManager.GetTermTranslation(description.ShopButtonTerm, true));
            ClearCurrentItem();
            _selectedBuilderItem = _selectedTab.Item.SelectedBuilderItem;
            _selectedBuilderItem.Selected += OnItemSelected;
            SetIcon(description);
        }

        // PORTED_RVA: 0x4cab0e8
        private void SetIcon(ShopButtonDescription description)
        {
            string notEnoughStackId = TryGetSelectedBuildingDescription(out IBuildingDescription buildingDescription)
                ? buildingDescription.GetNotEnoughStackId(_manager)
                : string.Empty;
            string iconId = string.IsNullOrEmpty(notEnoughStackId)
                ? description.DefaultIconId
                : _manager.References.InventoryStackViews[notEnoughStackId].Sprite;
            _container.SetIcon(_manager.LoadManager.GetSprite(iconId));
        }

        // PORTED_RVA: 0x4cab3ec
        private void HideShopButton()
        {
            ClearCurrentItem();
            _container.SetActive(false);
        }

        // PORTED_RVA: 0x4cab588
        private void OnButtonClick()
        {
            if (_shopButtonDescription == null)
            {
                return;
            }

            string dialogId = _shopButtonDescription.DialogIdLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            string dialogParam = _shopButtonDescription.DialogParamsLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            string tabId = _selectedTab.Item.Description.Id;
            string itemId = TryGetSelectedBuildingDescription(out IBuildingDescription buildingDescription)
                ? buildingDescription.Id
                : string.Empty;

            _battleController.BattleUiModelView.UiSelection.Item = UiState.Main;
            _battleController.BuilderController.ChangeBuilderMode(false);

            Dictionary<string, object> param = new Dictionary<string, object>
            {
                ["pack_id"] = dialogParam,
                ["action"] = (Action)(() => OnShopHide(tabId, itemId))
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(dialogId, param);
            _shopButtonDescription.ShopButtonReward.Award(_manager.Player);
        }

        // PORTED_RVA: 0x4cab4bc
        private bool TryGetSelectedBuildingDescription(out IBuildingDescription buildingDescription)
        {
            buildingDescription = null;
            if (_selectedBuilderItem?.Item == null)
            {
                return false;
            }

            return _selectedBuilderItem.Item.TryGetBuildingDescription(out buildingDescription);
        }

        // PORTED_RVA: 0x4cabb48
        private void OnShopHide(string tabId, string itemId)
        {
            _battleController.BattleUiModelView.UiSelection.Item = UiState.Builder;
            _battleController.BuilderController.ChangeBuilderMode(true);
            _battleController.BattleUiController.Container.BuilderUiController.SelectTab(tabId);
            _battleController.BattleUiController.Container.BuilderUiController.SelectBuilderItem(itemId);
        }

        // PORTED_RVA: 0x4caaf08
        private void ClearCurrentItem()
        {
            if (_selectedBuilderItem != null)
            {
                _selectedBuilderItem.Selected -= OnItemSelected;
            }
            _selectedBuilderItem = null;
        }

        // PORTED_RVA: 0x4cabc68
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4cabc6c
        public ShopButtonController()
        {
        }
    }
}
