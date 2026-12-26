// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.TableModeItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponSlots;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class TableModeItemsController : ControllerBase
    {
        [SerializeField]
        private TableModeItemController _slotPrefab;

        [SerializeField]
        private Transform _slotContainer;

        private string _slotId;
        private GameManager _manager;
        private WeaponInventoryStack _tempStack;
        private WeaponTableNotifyController _notify;
        private WeaponInventoryStack _stack;
        private readonly Selection<TableModeItemController> _selection = new Selection<TableModeItemController>();
        private readonly Dictionary<string, TableModeItemController> _linkModes = new Dictionary<string, TableModeItemController>();
        private readonly List<TableModeItemController> _slotCellList = new List<TableModeItemController>();

        private event Action<TableModeItemController> OnSelectMode;

        // PORTED_RVA: 0x4db29f4
        public TableModeItemController SelectedItem => _selection.Item;

        // PORTED_RVA: 0x4db2a3c
        public void Init(GameManager manager, WeaponTableNotifyController notify, WeaponInventoryStack stack, WeaponInventoryStack tempStack, string slotId, string savedModule, IEnumerable<string> sortedModuleIds)
        {
            _manager = manager;
            _notify = notify;
            _stack = stack;
            _tempStack = tempStack;
            _slotId = slotId;
            Clear();
            WeaponSlot stackSlot = _stack.GetSlot(slotId);
            WeaponSlotDescription slotDescription = _manager.References.WeaponSlots[_slotId];
            bool allLocked = true;
            foreach (string moduleId in sortedModuleIds)
            {
                TableModeItemController item = Instantiate(_slotPrefab, _slotContainer);
                bool saved = savedModule == moduleId;
                bool mounted = stackSlot.CurrentModule.Id == moduleId;
                bool hasDuplicated = slotDescription.HasDuplicatedModuleInSharedSlots(tempStack, moduleId);
                bool hasIncompatible = slotDescription.HasIncompatibleModuleInSharedSlots(_manager.References, tempStack, moduleId);
                item.Init(_manager, _selection, moduleId, mounted, saved, hasDuplicated, hasIncompatible);
                if (allLocked && moduleId != slotDescription.DefaultModule)
                {
                    allLocked = item.GetAvailableStatus() != ModeCheckResult.Available;
                }

                _linkModes[moduleId] = item;
                _slotCellList.Add(item);
            }

            if (allLocked)
            {
                _notify.ShowNotify(ModeCheckResult.None);
            }

            Attach();
        }

        // PORTED_RVA: 0x4db3058
        private void Clear()
        {
            Detach();
            foreach (TableModeItemController item in _slotCellList)
            {
                item.Dispose();
                Destroy(item.gameObject);
            }

            _linkModes.Clear();
            _slotCellList.Clear();
        }

        // PORTED_RVA: 0x4db320c
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4db32b0
        public void SelectFirst(string slotId)
        {
            WeaponSlot slot = _tempStack.GetSlot(slotId);
            if (slot != null)
            {
                SelectModule(slot.CurrentModule.Id);
            }
        }

        // PORTED_RVA: 0x4db335c
        public void SelectModule(string moduleId)
        {
            if (_linkModes.ContainsKey(moduleId))
            {
                _selection.Item = _linkModes[moduleId];
            }
        }

        // PORTED_RVA: 0x4db33e0
        public void AddOnSelectMode(Action<TableModeItemController> onSelectMode)
        {
            OnSelectMode += onSelectMode;
        }

        // PORTED_RVA: 0x4db33e4
        private void OnSelected(Selection<TableModeItemController> self, TableModeItemController olditem, TableModeItemController newitem)
        {
            OnSelectMode?.Invoke(newitem);
        }

        // PORTED_RVA: 0x4db3480
        private void Detach()
        {
            OnSelectMode = null;
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
                _selection.Item = null;
            }
        }

        // PORTED_RVA: 0x4db3570
        public override void Dispose()
        {
            Clear();
        }

        // PORTED_RVA: 0x4db3574
        public TableModeItemsController()
        {
        }
    }
}
