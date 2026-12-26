// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretStatsController : ControllerBase
    {
        [Space]
        public Image FuelBar;
        public Image DurabilityBar;
        [Space]
        public CustomText TimeLabel;
        public CustomText AttackLabel;
        private float _maxFuel;
        private StaticResource _fuelTs;
        private LimitedResource _durability;
        private GameManager _manager;
        private CharacterModel _turetCharacter;
        private BuilderTurretViewDescription _view;

        // PORTED_RVA: 0x5155944
        public BuilderTurretStatsController()
        {
        }

        // PORTED_RVA: 0x51549ac
        public void Init(GameManager manager, CharacterModel turetCharacter, BuilderTurretViewDescription view)
        {
            _view = view;
            _manager = manager;
            _turetCharacter = turetCharacter;

            AttackLabel.text = manager.References.WeaponStatAmounts["damage"]
                .Generate(_manager.Player, _turetCharacter.Weapon, null)
                .ToString();

            _durability = _turetCharacter.Stats.Get<LimitedResource>("health");
            _durability.AmountChanged += OnDurabilityChanged;

            _fuelTs = _turetCharacter.Stats.Get<StaticResource>("fuel_ts");
            _fuelTs.AmountChanged += OnFuelTsChanged;

            _maxFuel = (float)_manager.References.Amounts[_view.MaxFuelAmountId].Amount.Generate(_manager.Player);
            UpdateDurability();
            UpdateFuel();
        }

        // PORTED_RVA: 0x51557c4
        private void UpdateDurability()
        {
            DurabilityBar.fillAmount = (float)(_durability.GetAmount() / _durability.Maximum);
        }

        // PORTED_RVA: 0x5155830
        private void OnDurabilityChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x5155834
        private void OnFuelTsChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateFuel();
        }

        // PORTED_RVA: 0x51553e4
        public void UpdateFuel()
        {
            int time = (int)(_fuelTs.GetAmount() - _manager.TsNow.Now);
            TimeLabel.text = TextHelper.ParsTime(Math.Max(0, time), false);
            FuelBar.fillAmount = time / _maxFuel;
        }

        // PORTED_RVA: 0x5155838
        public override void Dispose()
        {
            if (_durability != null)
            {
                _durability.AmountChanged -= OnDurabilityChanged;
            }

            if (_fuelTs != null)
            {
                _fuelTs.AmountChanged -= OnFuelTsChanged;
            }
        }
    }
}
