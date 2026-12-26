// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.RepairInventoryCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class RepairInventoryCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController
    {
        private readonly global::Assets.Core.Models.Builder.Workbench.RepairWorkbench _workbench;
        private readonly global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _resultCell;

        // PORTED_RVA: 0x50c068c
        public RepairInventoryCellProxyController(global::Assets.Core.Models.Builder.Workbench.RepairWorkbench workbench, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int inventoryCellIndex, int scrollTrigger = 25)
            : base(cellController, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, inventoryCellIndex, scrollTrigger)
        {
            _workbench = workbench;
            _resultCell = _workbench.OutputInventories.InventoryParts[0].Cells[0];
            UpdateView(_workbench);
            _workbench.Changed += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x50c0df8
        private void OnInventoriesChanged(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateView(_workbench);
        }

        // PORTED_RVA: 0x50c091c
        private void UpdateView(global::Assets.Core.Models.Builder.Workbench.RepairWorkbench workbench)
        {
            if (!_resultCell.IsEmpty())
            {
                if (!_inventoryCell.IsEmpty())
                {
                    return;
                }
                global::Assets.Core.Models.Builder.Workbench.RepairWithSparePartsWorkbenchRecipeDescription recipe = workbench.GetRecipeForItem(_resultCell.Stack.Id);
                if (recipe != null && _inventoryCell.CellIndex < recipe.SpareParts.Count)
                {
                    string stackId = recipe.SpareParts[_inventoryCell.CellIndex].Item1;
                    global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                    Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                    Container.IconDefaultSprite = _manager.LoadManager.GetSprite(stackView.Sprite);
                    Container.Icon.enabled = true;
                    global::Assets.Core.Extensions.UiExtension.SetPreparedColor(Container.Icon, Container.BlockedSpriteColor);
                    Container.Icon.SetNativeSize();
                    Container.Icon.rectTransform.anchoredPosition = global::UnityEngine.Vector3.zero;
                    return;
                }
            }
            Container.Icon.enabled = false;
            Container.IconDefaultSprite = null;
        }

        // PORTED_RVA: 0x50c0e00
        public override void SetHighlight()
        {
            if (_isActive && !_highlighted)
            {
                _highlighted = true;
                if (Container.Highlight != null)
                {
                    global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.Highlight.gameObject, true);
                }
            }
        }

        // PORTED_RVA: 0x50c0eb8
        public override void ResetHighlight()
        {
            if (_isActive && _highlighted)
            {
                _highlighted = false;
                if (Container.Highlight != null)
                {
                    global::Extensions.StringExtensionCanvasExtension.SetSafeActive(Container.Highlight.gameObject, false);
                }
            }
        }

        // PORTED_RVA: 0x50c0f6c
        protected override void OnStackDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (newItem != null && _isActive && !newItem.IsEmpty() && _resultCell != newItem && CheckHighlight(newItem))
            {
                SetHighlight();
            }
        }

        // PORTED_RVA: 0x50c1054
        private bool CheckHighlight(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (_resultCell.IsEmpty())
            {
                return _workbench.CheckCanItemBeRepaired(newItem.Stack.Id) && _resultCell == _inventoryCell;
            }
            global::Assets.Core.Models.Builder.Workbench.RepairWithSparePartsWorkbenchRecipeDescription recipe = _workbench.RepairRecipe;
            if (recipe == null)
            {
                return false;
            }
            for (int i = 0; i < recipe.SpareParts.Count; i++)
            {
                if (_workbench.InputInventories.InventoryParts[0].Cells[i] == _inventoryCell && recipe.SpareParts[i].Item1 == newItem.Stack.Id)
                {
                    return i < recipe.SpareParts.Count;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x50c14e0
        public override void Dispose()
        {
            base.Dispose();
            _workbench.Changed -= OnInventoriesChanged;
        }
    }
}
