// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModeItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.WeaponModules.View;
using Assets.Core.Models.WeaponSlots;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModeItemsController : ControllerBase
    {
        public ModeItemsContainer Container;
        private readonly List<ModeItemController> _modes = new List<ModeItemController>();
        private readonly Selection<ModeItemController> _selection = new Selection<ModeItemController>();
        private GameManager _manager;
        private string _weaponId;

        // PORTED_RVA: 0x4dc4270
        private event Action<string> OnSelectMode;

        // PORTED_RVA: 0x4dc43d0
        public void Init(GameManager manager, string weaponId)
        {
            _manager = manager;
            _weaponId = weaponId;
            WeaponInventoryStackDescription stackDescription = (WeaponInventoryStackDescription)_manager.References.InventoryStacks[_weaponId];
            foreach (ModeItemController mode in _modes)
            {
                mode.Dispose();
            }

            _modes.Clear();
            HashSet<string> moduleIds = new HashSet<string>();
            foreach (string slotId in stackDescription.Slots)
            {
                WeaponSlotDescription slotDescription = _manager.References.WeaponSlots[slotId];
                foreach (string moduleId in slotDescription.Modules)
                {
                    if (moduleId != slotDescription.DefaultModule)
                    {
                        moduleIds.Add(moduleId);
                    }
                }
            }

            foreach (string moduleId in moduleIds.OrderBy(GetModulesSortOrder))
            {
                ModeItemController item = Instantiate(Container.ItemCellView, Container.ItemContainer);
                item.Init(_manager, _selection, moduleId);
                _modes.Add(item);
            }

            Container.Scroll.verticalNormalizedPosition = 1f;
            Attach();
        }

        // PORTED_RVA: 0x4dc4f64
        public void SelectFirst()
        {
            if (_modes.Count <= 0)
            {
                return;
            }

            _selection.Item = _modes[0];
        }

        // PORTED_RVA: 0x4dc5008
        public void AddOnSelectMode(Action<string> onSelectMode)
        {
            OnSelectMode += onSelectMode;
        }

        // PORTED_RVA: 0x4dc500c
        public override void Dispose()
        {
            Detach();
            foreach (ModeItemController mode in _modes)
            {
                mode.Dispose();
            }

            _modes.Clear();
        }

        // PORTED_RVA: 0x4dc4ec0
        private void Attach()
        {
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4dc5188
        private void Detach()
        {
            OnSelectMode = null;
            if (_selection == null)
            {
                return;
            }

            _selection.Selected -= OnSelected;
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4dc5278
        private int GetModulesSortOrder(string modeId)
        {
            if (_manager.References.WeaponModules[modeId].Requirement.Check(_manager.Player))
            {
                return 2;
            }

            WeaponModuleView view = _manager.References.WeaponModuleView[modeId];
            BuildingCollection collection = _manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
            return collection.Description.Requirement.Check(_manager.Player) ? 0 : 1;
        }

        // PORTED_RVA: 0x4dc551c
        private void OnSelected(Selection<ModeItemController> self, ModeItemController olditem, ModeItemController newitem)
        {
            if (olditem == newitem || OnSelectMode == null)
            {
                return;
            }

            OnSelectMode(newitem.ModeId);
            if (newitem != null)
            {
                _manager.SoundManager.PlaySound("sounds/interface/weapon_modify");
            }
        }

        // PORTED_RVA: 0x4dc5614
        public ModeItemsController()
        {
        }
    }
}
