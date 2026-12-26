// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponStatController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.Weapon.Views;
using Assets.Core.Models.WeaponStatAmount.View;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponStatController : ControllerBase
    {
        [SerializeField]
        private WeaponStatContainer _container;

        private string _statId;
        private GameManager _manager;
        private WeaponInventoryStack _baseStack;
        private WeaponInventoryStack _tempStack;
        private IWeaponStatAmountView _statView;
        private WeaponView _weaponView;
        private WeaponDescription _weaponDescription;
        private float _min;
        private float _max;
        private Player _player;

        // PORTED_RVA: 0x4db658c
        public void Init(GameManager manager, WeaponInventoryStack baseStack, WeaponInventoryStack tempStack, string statId)
        {
            Detach();
            _statId = statId;
            _manager = manager;
            _player = _manager.Player;
            _baseStack = baseStack;
            _tempStack = tempStack;
            WeaponItemDescription weaponItemDescription = _manager.References.Items.Get<WeaponItemDescription>(_baseStack.Id);
            _weaponDescription = _manager.References.Weapons[weaponItemDescription.WeaponId];
            _weaponView = _manager.References.WeaponViews[_weaponDescription.Id];
            _statView = _manager.References.WeaponStatAmountsView[_statId];
            KeyValuePair<float, float> range = _weaponView.Stats[_statId];
            _min = range.Key;
            _max = range.Value;
            _container.NameLabel.text = LocalizationManager.GetTermTranslation(_statView.Name);
            UpdateView();
            _container.Root.SetSafeActive(true);
            Attach();
        }

        // PORTED_RVA: 0x4db6ec4
        private void OnSlotsChanged(WeaponInventoryStack stack)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4db69d4
        private void UpdateView()
        {
            double baseVal = _statView.Generate(_player, _weaponDescription, _baseStack);
            float baseNorm = _min == _max ? 0f : Mathf.Clamp01(((float)baseVal - _min) / (_max - _min));
            double tempVal = _statView.Generate(_player, _weaponDescription, _tempStack);
            float tempNorm = _min == _max ? 0f : Mathf.Clamp01(((float)tempVal - _min) / (_max - _min));

            if (baseNorm <= tempNorm)
            {
                _container.WhiteBar.fillAmount = baseNorm;
                _container.GreenBar.fillAmount = _statView.Inverse ? 0f : tempNorm;
                _container.RedBar.fillAmount = _statView.Inverse ? tempNorm : 0f;
            }
            else
            {
                _container.WhiteBar.fillAmount = tempNorm;
                _container.GreenBar.fillAmount = _statView.Inverse ? baseNorm : 0f;
                _container.RedBar.fillAmount = _statView.Inverse ? 0f : baseNorm;
            }
        }

        // PORTED_RVA: 0x4db6ec8
        public override void Dispose()
        {
            Detach();
            if (_container.Root.activeSelf)
            {
                _container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4db6904
        private void Detach()
        {
            if (_baseStack != null)
            {
                _baseStack.SlotsChanged -= OnSlotsChanged;
            }

            if (_tempStack != null)
            {
                _tempStack.SlotsChanged -= OnSlotsChanged;
            }
        }

        // PORTED_RVA: 0x4db6e00
        private void Attach()
        {
            _baseStack.SlotsChanged += OnSlotsChanged;
            _tempStack.SlotsChanged += OnSlotsChanged;
        }

        // PORTED_RVA: 0x4db6ef4
        public WeaponStatController()
        {
        }
    }
}
