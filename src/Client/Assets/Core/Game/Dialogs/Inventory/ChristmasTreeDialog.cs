// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ChristmasTreeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ChristmasTreeDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private ChristmasTreeUiContainer _uiContainer;
        private InventoryButtonsHandler _buttonsHandler;
        private IResource _ratingResource;
        private IAmount _ratingAmount;

        // PORTED_RVA: 0x5029608
        public override string DialogId => "christmas_tree";

        // PORTED_RVA: 0x5029648
        protected override GameObject GetRoot()
        {
            return _uiContainer.Root;
        }

        // PORTED_RVA: 0x5029660
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5029664
        protected override void OnShow()
        {
            _uiContainer = InventoryUiController.Container.Get<ChristmasTreeUiContainer>("christmas_tree");
            _uiContainer.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);

            PlayerInventoriesModel playerInventories = Manager.Player.Get<PlayerInventoriesModel>("player_inventories");
            IInventories inventories = playerInventories.Get("christmas_tree");
            IInventory inventoryPart = inventories.InventoryParts[0];

            for (int i = 0; i < _uiContainer.InventoryCells.Count; i++)
            {
                InitCell(inventoryPart, i, inventories);
            }

            IDictionary<string, object> paramsNode = Manager.References.ContentViews["christmas_tree_dialog"].ParamsNode;
            string resourceId = paramsNode.GetString("resource_id", string.Empty);
            _ratingResource = Manager.Player.Resources[resourceId];
            string amountId = paramsNode.GetString("amount_id", string.Empty);
            _ratingAmount = Manager.References.Amounts[amountId].Amount;

            _buttonsHandler = new FilterButtonsHandler(Manager, SceneController, InventoryUiController, inventories);
            UpdateRatingView();
        }

        // PORTED_RVA: 0x5029c5c
        private void InitCell(IInventory inventoryPart, int cellIndex, IInventories inventories)
        {
            IInventoryCell cell = inventoryPart.Cells[cellIndex];
            InventoryCellController controller = _uiContainer.InventoryCells[cellIndex];
            controller.Init(Manager, InventoryUiController.InventoryViewModel, inventories, cell, 0, cellIndex);
            controller.SetActive(true);
            InventoryUiController.InventoryViewModel.AddSlot(cell, controller);
            cell.Changed += InventoryCellOnChanged;
        }

        // PORTED_RVA: 0x5029f90
        private void DisposeCell(IInventory inventoryPart, int cellIndex)
        {
            IInventoryCell cell = inventoryPart.Cells[cellIndex];
            InventoryCellController controller = _uiContainer.InventoryCells[cellIndex];
            InventoryUiController.InventoryViewModel.RemoveSlot(cell);
            controller.SetActive(false);
            controller.Dispose();
            cell.Changed -= InventoryCellOnChanged;
        }

        // PORTED_RVA: 0x502a198
        protected override void OnHide()
        {
            _uiContainer.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryDialogOnHide(InventoryUiController);
        }

        // PORTED_RVA: 0x5029e9c
        private void UpdateRatingView()
        {
            _uiContainer.RatingCount.text = ((int)_ratingResource.GetAmount()).ToString();
        }

        // PORTED_RVA: 0x502a5a4
        private void InventoryCellOnChanged(IInventoryCell cell)
        {
            CalculateRatingPoints();
            UpdateRatingView();
            if (cell.Stack != null && cell.Stack.GetAmount() > 0)
            {
                Manager.SoundManager.PlaySound("sounds_new_year_toy");
            }
        }

        // PORTED_RVA: 0x502a774
        private void CalculateRatingPoints()
        {
            _ratingResource.SetAmount(_ratingAmount.Generate(Manager.Player));
        }

        // PORTED_RVA: 0x502a33c
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;

            if (_uiContainer != null)
            {
                PlayerInventoriesModel playerInventories = Manager.Player.Get<PlayerInventoriesModel>("player_inventories");
                IInventories inventories = playerInventories.Get("christmas_tree");
                IInventory inventoryPart = inventories.InventoryParts[0];
                for (int i = 0; i < _uiContainer.InventoryCells.Count; i++)
                {
                    DisposeCell(inventoryPart, i);
                }
            }
        }

        // PORTED_RVA: 0x502a8b8
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x502a8c0
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x502a8c8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x502a8cc
        public ChristmasTreeDialog()
        {
        }
    }
}
