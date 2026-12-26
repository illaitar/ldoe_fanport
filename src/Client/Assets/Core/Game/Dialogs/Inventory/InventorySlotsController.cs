// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventorySlotsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventorySlotsController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Dialogs.Inventory.Containers.InventorySlotsContainer Container;
        private readonly global::System.Collections.Generic.HashSet<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController> _sealedCellControllers;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;
        private int _lastCellViewIndex;
        private int _scrollTrigger;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel _inventoryViewModel;

        // PORTED_RVA: 0x506323c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, int scrollTrigger = 25)
        {
            _manager = manager;
            _inventories = inventories;
            _scrollTrigger = scrollTrigger;
            _inventoryViewModel = inventoryViewModel;
            InitInventories(inventories);
            AttachInventories(inventories);
            ActivateCells();
            ActivateSealedRaycast();
        }

        // PORTED_RVA: 0x5063bb0
        public void ResetHighlight()
        {
            foreach (var cell in global::System.Linq.Enumerable.Where(Container.Cells, cell => cell != null))
            {
                cell.ResetHighlight();
            }
        }

        // PORTED_RVA: 0x5063a80
        private void ActivateSealedRaycast()
        {
            foreach (var cell in _sealedCellControllers)
            {
                cell.SetRaycastActive(true);
            }
        }

        // PORTED_RVA: 0x50636f4
        private void ActivateCells()
        {
            foreach (var cellController in global::System.Linq.Enumerable.Where(Container.Cells, cellController => cellController != null))
            {
                cellController.SetActive(cellController.IsInitialized);
            }
        }

        // PORTED_RVA: 0x5063554
        private void AttachInventories(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            inventories.InventoryAdded += InventoriesOnInventoryAdded;
            inventories.InventoryRemoved += InventoriesOnInventoryRemoved;
        }

        // PORTED_RVA: 0x5063f24
        private void InventoriesOnInventoryAdded(global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory)
        {
            DisposeSealedCells();
            InitInventoryCells(inventory, inventories.InventoryParts.Count - 1, inventory.Cells.Count);
            foreach (var cell in Container.Cells)
            {
                cell.UpdateNeedScroll();
            }
            InitSealedCells();
            ActivateSealedRaycast();
        }

        // PORTED_RVA: 0x50645cc
        private void InventoriesOnInventoryRemoved(global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory)
        {
            DisposeSealedCells();
            DisposeInventoryCells(inventory);
            foreach (var part in _inventories.InventoryParts)
            {
                DisposeInventoryCells(part);
            }
            InitInventories(_inventories);
            ActivateSealedRaycast();
            foreach (var cell in Container.Cells)
            {
                cell.UpdateNeedScroll();
            }
        }

        // PORTED_RVA: 0x50632b8
        private void InitInventories(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            _lastCellViewIndex = 0;
            for (int i = 0; i < inventories.InventoryParts.Count; i++)
            {
                var part = _inventories.InventoryParts[i];
                if (part.Description.IsVisible)
                {
                    InitInventoryCells(part, i, global::UnityEngine.Mathf.Min(part.Cells.Count, Container.Cells.Count));
                }
            }
            for (int i = _lastCellViewIndex; i < Container.Cells.Count; i++)
            {
                var cell = Container.Cells[i];
                cell.SealedInit(_manager, _inventoryViewModel, _inventories, _scrollTrigger);
                _sealedCellControllers.Add(cell);
            }
        }

        // PORTED_RVA: 0x50644fc
        private void InitSealedCells()
        {
            for (int i = _lastCellViewIndex; i < Container.Cells.Count; i++)
            {
                var cell = Container.Cells[i];
                cell.SealedInit(_manager, _inventoryViewModel, _inventories, _scrollTrigger);
                _sealedCellControllers.Add(cell);
            }
        }

        // PORTED_RVA: 0x5064310
        private void InitInventoryCells(global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory, int inventoryIndex, int cellsCount)
        {
            for (int i = 0; i < cellsCount; i++)
            {
                var modelCell = inventory.Cells[i];
                var cellController = Container.Cells[_lastCellViewIndex];
                if (cellController != null)
                {
                    cellController.Init(_manager, _inventoryViewModel, _inventories, modelCell, inventoryIndex, i, _scrollTrigger);
                    cellController.SetActive(true);
                    _inventoryViewModel.AddSlot(modelCell, cellController);
                }
                _lastCellViewIndex++;
            }
        }

        // PORTED_RVA: 0x5064b5c
        private void DetachInventories(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            inventories.InventoryAdded -= InventoriesOnInventoryAdded;
            inventories.InventoryRemoved -= InventoriesOnInventoryRemoved;
        }

        // PORTED_RVA: 0x5064cfc
        private void DisposeInventories(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            foreach (var part in inventories.InventoryParts)
            {
                DisposeInventoryCells(part);
            }
            DisposeSealedCells();
        }

        // PORTED_RVA: 0x50641a0
        private void DisposeSealedCells()
        {
            foreach (var cell in _sealedCellControllers)
            {
                cell.SetActive(false);
                cell.Dispose();
            }
            _sealedCellControllers.Clear();
        }

        // PORTED_RVA: 0x50648a4
        private void DisposeInventoryCells(global::Assets.Core.Models.InventoryModels.Inventory.IInventory inventory)
        {
            foreach (var modelCell in inventory.Cells)
            {
                if (_inventoryViewModel.Slots.TryGetValue(modelCell, out var slot))
                {
                    _inventoryViewModel.RemoveSlot(modelCell);
                    slot.SetActive(false);
                    slot.Dispose();
                }
                _lastCellViewIndex--;
            }
        }

        // PORTED_RVA: 0x5064ea4
        public override void Dispose()
        {
            if (_inventories == null)
            {
                return;
            }
            DisposeInventories(_inventories);
            DetachInventories(_inventories);
            _inventories = null;
        }

        // PORTED_RVA: 0x5064ef0
        public InventorySlotsController()
        {
            _sealedCellControllers = new global::System.Collections.Generic.HashSet<global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController>();
        }
    }
}
