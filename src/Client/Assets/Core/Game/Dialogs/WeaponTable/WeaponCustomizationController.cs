// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponCustomizationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.WeaponModules;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponCustomizationController : ControllerBase
    {
        [SerializeField]
        private WeaponCustomizationContainer _container;

        private GameManager _manager;
        private WeaponModPresetsModel _weaponModPresets;
        private Player _player;
        private string _contentViewId;
        private HashSet<string> _filterData;
        private HashSet<string> _stackTags;

        // PORTED_RVA: 0x4db56cc
        public void Init(Player player, GameManager manager, HashSet<string> filterData, HashSet<string> stackTags, string contentViewId)
        {
            _manager = manager;
            _player = player;
            _contentViewId = contentViewId;
            _weaponModPresets = _player.WeaponModPresets;
            _filterData = filterData;
            _stackTags = stackTags;
            _container.WeaponTableMenu.AddOnWeaponSelect(OnWeaponSelect);
            _container.WeaponTableMenu.Init(_manager, filterData, stackTags);
            _container.WeaponTableMenu.SelectFirst();
        }

        // PORTED_RVA: 0x4db6014
        private void OnWeaponSelect(IInventoryStack stack)
        {
            _container.WeaponTableMods.Dispose();
            _container.WeaponTableMods.Init(_manager, (WeaponInventoryStack)stack, _weaponModPresets, _filterData, _stackTags, _contentViewId);
        }

        // PORTED_RVA: 0x4db652c
        public override void Dispose()
        {
            _container.WeaponTableMods.Dispose();
            _container.WeaponTableMenu.Dispose();
        }

        // PORTED_RVA: 0x4db6584
        public WeaponCustomizationController()
        {
        }
    }
}
