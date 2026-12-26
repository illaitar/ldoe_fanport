// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.WeaponItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class WeaponItemsController : ControllerBase
    {
        public WeaponItemsContainer Container;
        private GameManager _manager;
        private readonly Selection<WeaponItemController> _selection = new Selection<WeaponItemController>();
        private readonly List<WeaponItemController> _weapons = new List<WeaponItemController>();

        // PORTED_RVA: 0x4dc5fe0
        private event Action<string> OnSelectWeapon;

        // PORTED_RVA: 0x4dc6140
        public void Init(GameManager manager, HashSet<string> filterData)
        {
            _manager = manager;
            foreach (WeaponItemController weapon in _weapons)
            {
                weapon.Dispose();
            }

            foreach (string weaponId in _manager.References.WeaponModuleView.Weapons.Where(weaponId => filterData.Count == 0 || filterData.Contains(weaponId)))
            {
                WeaponItemController item = Instantiate(Container.ItemCellView, Container.ItemContainer);
                item.Init(_manager, _selection, weaponId);
                item.SetSelected(false);
                _weapons.Add(item);
            }

            Container.Scroll.verticalNormalizedPosition = 1f;
            Attach();
        }

        // PORTED_RVA: 0x4dc67d4
        public override void Dispose()
        {
            Detach();
            foreach (WeaponItemController weapon in _weapons)
            {
                weapon.Dispose();
            }
        }

        // PORTED_RVA: 0x4dc6a00
        public void SelectFirst()
        {
            if (_weapons.Count <= 0)
            {
                return;
            }

            _selection.Item = _weapons[0];
        }

        // PORTED_RVA: 0x4dc6aa4
        public void AddOnSelectWeapon(Action<string> onSelectWeapon)
        {
            OnSelectWeapon += onSelectWeapon;
        }

        // PORTED_RVA: 0x4dc6730
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4dc6910
        private void Detach()
        {
            OnSelectWeapon = null;
            if (_selection == null)
            {
                return;
            }

            _selection.Selected -= OnSelected;
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4dc6aa8
        private void OnSelected(Selection<WeaponItemController> self, WeaponItemController oldItem, WeaponItemController newItem)
        {
            if (oldItem != null)
            {
                oldItem.SetSelected(false);
            }

            if (newItem != null)
            {
                newItem.SetSelected(true);
            }

            if (oldItem != newItem && OnSelectWeapon != null)
            {
                OnSelectWeapon(newItem.WeaponId);
            }
        }

        // PORTED_RVA: 0x4dc6bb4
        public WeaponItemsController()
        {
        }
    }
}
