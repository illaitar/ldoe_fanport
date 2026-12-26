// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetCategoryController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public sealed class EquipmentSetCategoryController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly Selection<SetDescription> _equipmentSetSelection;
        private readonly Selection<string> _tagSelection;
        private readonly List<InventoryCellController> _inventoryCells;
        private readonly EquipmentSetCategoryContainer _container;
        private readonly string _defaultIcon;

        // PORTED_RVA: 0x50e1ec4
        // PORTED_RVA: 0x50e1ecc
        public InventoryCellController BestStackCell { get; private set; }

        // PORTED_RVA: 0x50e1ed4
        public string Tag { get; }

        // PORTED_RVA: 0x50e1edc
        public EquipmentSetCategoryController(
            GameManager manager,
            Selection<SetDescription> equipmentSetSelection,
            Selection<string> tagSelection,
            string tag,
            List<InventoryCellController> inventoryCells,
            EquipmentSetCategoryContainer container,
            string defaultIcon)
        {
            _manager = manager;
            _equipmentSetSelection = equipmentSetSelection;
            _tagSelection = tagSelection;
            _container = container;
            _inventoryCells = inventoryCells;
            Tag = tag;
            _defaultIcon = defaultIcon;
            foreach (InventoryCellController cell in _inventoryCells)
            {
                cell.transform.SetParent(_container.CellsRoot);
            }
        }

        // PORTED_RVA: 0x50e20f0
        protected override void OnActivate()
        {
            UpdateBestItem();
            UpdateCount();
            UpdateButtonState();
            UpdateCategory();
            Attach();
        }

        // PORTED_RVA: 0x50e2cf0
        protected override void OnDeactivate()
        {
            Detach();
            _container.Root.SetSafeActive(false);
            _container.BestItemController.Dispose();
        }

        // PORTED_RVA: 0x50e2984
        private void Attach()
        {
            _equipmentSetSelection.Selected += OnEquipmentSetSelected;
            _tagSelection.Selected += OnGroupSelected;
            _container.Button.onClick.AddListener(OnCategoryButtonClicked);
            foreach (InventoryCellController cell in _inventoryCells)
            {
                cell.CellModel.Changed += OnInventoryCellChanged;
            }
        }

        // PORTED_RVA: 0x50e2d08
        private void Detach()
        {
            _equipmentSetSelection.Selected -= OnEquipmentSetSelected;
            _tagSelection.Selected -= OnGroupSelected;
            _container.Button.onClick.RemoveListener(OnCategoryButtonClicked);
            foreach (InventoryCellController cell in _inventoryCells)
            {
                cell.CellModel.Changed -= OnInventoryCellChanged;
            }
        }

        // PORTED_RVA: 0x50e30bc
        private void OnInventoryCellChanged(IInventoryCell cell)
        {
            UpdateBestItem();
            UpdateCount();
        }

        // PORTED_RVA: 0x50e2120
        private void UpdateBestItem()
        {
            BestStackCell = _inventoryCells.First();
            foreach (InventoryCellController cell in _inventoryCells)
            {
                if (!cell.CellModel.IsEmpty())
                {
                    IDurabilityInventoryStack durabilityStack = (IDurabilityInventoryStack)cell.CellModel.Stack;
                    if (BestStackCell.CellModel.Stack == null ||
                        durabilityStack.Durability > ((IDurabilityInventoryStack)BestStackCell.CellModel.Stack).Durability)
                    {
                        BestStackCell = cell;
                    }
                }
            }
            _container.BestItemController.UpdateStack(BestStackCell.CellModel.Stack);
        }

        // PORTED_RVA: 0x50e26fc
        private void UpdateCount()
        {
            int count = _inventoryCells.Count(cell => !cell.CellModel.IsEmpty());
            _container.Count.text = string.Format("{0}/{1}", count, _inventoryCells.Count);
        }

        // PORTED_RVA: 0x50e30d4
        private void OnCategoryButtonClicked()
        {
            if (_tagSelection.Item != Tag)
            {
                _tagSelection.Item = Tag;
            }
        }

        // PORTED_RVA: 0x50e315c
        private void OnEquipmentSetSelected(Selection<SetDescription> self, SetDescription oldItem, SetDescription newItem)
        {
            UpdateCategory();
        }

        // PORTED_RVA: 0x50e2914
        private void UpdateCategory()
        {
            SetDescription set = _equipmentSetSelection.Item;
            if (set == null || set.GetAppropriateStack(Tag) != null)
            {
                EnableCategory();
            }
            else
            {
                DisableCategory();
            }
        }

        // PORTED_RVA: 0x50e3160
        private void EnableCategory()
        {
            _container.Root.SetSafeActive(true);
            _container.BestItemController.Init(_manager, _equipmentSetSelection, Tag, _defaultIcon);
        }

        // PORTED_RVA: 0x50e3078
        private void DisableCategory()
        {
            _container.Root.SetSafeActive(false);
            _container.BestItemController.Dispose();
        }

        // PORTED_RVA: 0x50e31a8
        private void OnGroupSelected(Selection<string> self, string oldItem, string newItem)
        {
            if (newItem == Tag)
            {
                ShowCategory();
            }
            else
            {
                HideCategory();
            }
            UpdateButtonState();
        }

        // PORTED_RVA: 0x50e289c
        private void UpdateButtonState()
        {
            _container.ActiveState.State = _tagSelection.Item == Tag ? 0 : 1;
        }

        // PORTED_RVA: 0x50e31e4
        private void ShowCategory()
        {
            _container.ScrollGO.SetSafeActive(true);
        }

        // PORTED_RVA: 0x50e3204
        private void HideCategory()
        {
            _container.ScrollGO.SetSafeActive(false);
        }
    }
}
