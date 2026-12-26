// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.ModeSlotsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponSlots;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class ModeSlotsController : ControllerBase
    {
        [SerializeField]
        private ModeSlotController _slotPrefab;

        [SerializeField]
        private Transform _slotContainer;

        private readonly Selection<ModeSlotController> _selection = new Selection<ModeSlotController>();
        private GameManager _manager;
        private WeaponInventoryStack _tempStack;
        private readonly List<ModeSlotController> _slotCellList = new List<ModeSlotController>();

        private event Action<string> OnSelectSlot;

        // PORTED_RVA: 0x4db0784
        public void Init(GameManager manager, WeaponInventoryStack tempStack)
        {
            Clear();
            _manager = manager;
            _tempStack = tempStack;
            foreach (KeyValuePair<string, WeaponSlot> pair in _tempStack.Slots)
            {
                WeaponSlot slot = pair.Value;
                ModeSlotController slotController = Instantiate(_slotPrefab, _slotContainer);
                string modIcon = string.Empty;
                if (slot.Description.DefaultModule != slot.CurrentModule.Id)
                {
                    modIcon = _manager.References.WeaponModuleView[slot.CurrentModule.Id].Icon;
                }

                slotController.Init(_manager, _selection, pair.Key, modIcon);
                slotController.Container.StateGroup.State = 0;
                _slotCellList.Add(slotController);
            }

            Attach();
        }

        // PORTED_RVA: 0x4db0cd8
        private void Clear()
        {
            foreach (ModeSlotController slot in _slotCellList)
            {
                slot.Dispose();
                Destroy(slot.gameObject);
            }

            _slotCellList.Clear();
        }

        // PORTED_RVA: 0x4db0e8c
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4db0f30
        public void SelectFirst()
        {
            if (_slotCellList.Count > 0)
            {
                SelectSlot(_slotCellList[0].SlotId);
            }
        }

        // PORTED_RVA: 0x4db0fb0
        public void SelectSlot(string slotId)
        {
            _selection.Item = _slotCellList.Find(slot => slot.SlotId == slotId);
            foreach (ModeSlotController slot in _slotCellList)
            {
                slot.Container.StateGroup.State = slot.SlotId == slotId ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4db1344
        public void AddOnSelectSlot(Action<string> onSelectMode)
        {
            OnSelectSlot += onSelectMode;
        }

        // PORTED_RVA: 0x4db1348
        public void SetSlotAvailability(int slotIndex, bool availability)
        {
            if (slotIndex < _slotCellList.Count)
            {
                _slotCellList[slotIndex].SetSlotAvailability(availability);
            }
        }

        // PORTED_RVA: 0x4db13b8
        public override void Dispose()
        {
            Detach();
            Clear();
        }

        // PORTED_RVA: 0x4db13d0
        private void Detach()
        {
            OnSelectSlot = null;
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
                _selection.Item = null;
            }
        }

        // PORTED_RVA: 0x4db14c0
        private void OnSelected(Selection<ModeSlotController> self, ModeSlotController oldItem, ModeSlotController newItem)
        {
            OnSelectSlot?.Invoke(newItem.SlotId);
            if (oldItem != null)
            {
                oldItem.Container.StateGroup.State = 0;
                _manager.Player.RemoveStateTrigger(oldItem.Container.UiId);
            }

            if (newItem != null)
            {
                newItem.Container.StateGroup.State = 1;
                _manager.Player.AddStateTrigger(newItem.Container.UiId);
            }
        }

        // PORTED_RVA: 0x4db1648
        public ModeSlotsController()
        {
        }
    }
}
