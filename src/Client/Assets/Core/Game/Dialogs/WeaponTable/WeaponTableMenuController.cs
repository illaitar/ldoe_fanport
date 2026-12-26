// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableMenuController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableMenuController : ControllerBase
    {
        [SerializeField]
        private WeaponTableMenuContainer _container;

        private GameManager _manager;
        private readonly Selection<MenuPanelElementController> _selection = new Selection<MenuPanelElementController>();
        private readonly List<MenuPanelElementController> _slots = new List<MenuPanelElementController>();

        private event Action<IInventoryStack> _onWeaponSelect;

        // PORTED_RVA: 0x4db5824
        public void Init(GameManager manager, HashSet<string> filterData, HashSet<string> stackTags)
        {
            _manager = manager;
            Clear();
            IEnumerable<WeaponInventoryStack> stacks = _manager.Player.Character.Inventories.Stacks
                .Concat(_manager.Player.Character.Equip.Stacks)
                .OfType<WeaponInventoryStack>()
                .Where(stack => stackTags.Count == 0 || stack.Description.Tags.ContainsAny(stackTags))
                .Where(weaponStack => filterData.Count == 0 || filterData.Contains(weaponStack.GetDescription().Id));

            foreach (WeaponInventoryStack stack in stacks)
            {
                if (_manager.References.WeaponModuleView.Weapons.Contains(stack.Id))
                {
                    MenuPanelElementController slot = Instantiate(_container.WeaponSlotPrefab, _container.SlotContainer);
                    slot.Init(_manager, _selection, stack, true);
                    slot.Container.StateGroup.State = 0;
                    slot.Container.ChangeUIId("customize_weapon_" + stack.Id);
                    _slots.Add(slot);
                }
            }

            UpdateMenuItems();
            Attach();
        }

        // PORTED_RVA: 0x4db9524
        public void AddOnWeaponSelect(Action<IInventoryStack> onWeaponSelect)
        {
            _onWeaponSelect = onWeaponSelect;
        }

        // PORTED_RVA: 0x4db952c
        public override void Dispose()
        {
            _onWeaponSelect = null;
            Clear();
        }

        // PORTED_RVA: 0x4db5f90
        public void SelectFirst()
        {
            if (_slots.Count > 0)
            {
                _slots[0].Select();
            }
        }

        // PORTED_RVA: 0x4db9480
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4db954c
        private void Detach()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
                _selection.Item = null;
            }
        }

        // PORTED_RVA: 0x4db9628
        private void OnSelected(Selection<MenuPanelElementController> self, MenuPanelElementController oldItem, MenuPanelElementController newItem)
        {
            _onWeaponSelect?.Invoke(newItem.Stack);
            if (oldItem != null)
            {
                oldItem.Container.StateGroup.State = 0;
                _manager.Player.RemoveStateTrigger(oldItem.Container.UiId);
            }

            newItem.Container.StateGroup.State = newItem.IsInteractable ? 2 : 1;
            _manager.Player.AddStateTrigger(newItem.Container.UiId);
        }

        // PORTED_RVA: 0x4db947c
        private void Show(bool immediate = false)
        {
            UpdateMenuItems();
        }

        // PORTED_RVA: 0x4db9808
        private void UpdateMenuItems()
        {
            foreach (MenuPanelElementController slot in _slots)
            {
                if (slot.Inited)
                {
                    slot.UpdateSlots();
                }
            }
        }

        // PORTED_RVA: 0x4db9790
        private void Hide()
        {
        }

        // PORTED_RVA: 0x4db92a8
        private void Clear()
        {
            Detach();
            foreach (MenuPanelElementController slot in _slots)
            {
                slot.Dispose();
                Destroy(slot.gameObject);
            }

            _slots.Clear();
        }

        // PORTED_RVA: 0x4db9940
        public WeaponTableMenuController()
        {
        }
    }
}
