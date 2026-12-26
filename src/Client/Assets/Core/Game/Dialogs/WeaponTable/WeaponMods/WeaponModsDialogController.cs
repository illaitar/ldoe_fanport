// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.WeaponModsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class WeaponModsDialogController : ControllerBase
    {
        [SerializeField]
        private WeaponModsDialogContainer _container;
        private string _currentWeaponId;
        private string _currentModeId;
        private string _dialogId;
        private GameManager _manager;

        // PORTED_RVA: 0x4db8af4
        public void Init(GameManager manager, HashSet<string> filterData, string dialogId)
        {
            _manager = manager;
            _dialogId = dialogId;
            _container.Weapons.AddOnSelectWeapon(OnSelectWeapon);
            _container.Weapons.Init(_manager, filterData);
            _container.Weapons.SelectFirst();
            _manager.ModelView.UiFrameModelView.SetFrameMode(true, true);
        }

        // PORTED_RVA: 0x4dc6d0c
        private void OnSelectWeapon(string weaponId)
        {
            _currentWeaponId = weaponId;
            _container.Modes.Dispose();
            _container.Modes.AddOnSelectMode(OnSelectMode);
            _container.Modes.Init(_manager, _currentWeaponId);
            _container.Modes.SelectFirst();
        }

        // PORTED_RVA: 0x4dc6dfc
        private void OnSelectMode(string modeId)
        {
            _currentModeId = modeId;
            _container.ModCollection.Dispose();
            _container.ModCollection.Init(_manager, _currentModeId, _dialogId);
        }

        // PORTED_RVA: 0x4dc6e5c
        private void InnerDispose()
        {
            _container.ModCollection.Dispose();
            _container.Weapons.Dispose();
            _container.Modes.Dispose();
        }

        // PORTED_RVA: 0x4dc6ec0
        public override void Dispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4dc6ec4
        public WeaponModsDialogController()
        {
        }
    }
}
