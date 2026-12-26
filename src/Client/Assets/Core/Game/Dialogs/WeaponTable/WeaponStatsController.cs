// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.Weapon.Views;
using Assets.Core.Models.WeaponStatAmount;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponStatsController : ControllerBase
    {
        public CustomText DpsAmount;
        public CustomText DpsLabel;
        public GameObject DpsPanel;

        [Space]
        public List<WeaponStatController> Stats;

        private GameManager _manager;
        private WeaponDescription _weaponDescription;
        private ContentView _contentView;
        private Player _player;
        private WeaponInventoryStack _tempStack;
        private Arguments _arguments;

        // PORTED_RVA: 0x4db6efc
        public void Init(GameManager manager, WeaponInventoryStack baseStack, WeaponInventoryStack tempStack)
        {
            _tempStack = tempStack;
            _manager = manager;
            _player = _manager.Player;
            WeaponItemDescription weaponItemDescription = _manager.References.Items.Get<WeaponItemDescription>(baseStack.Id);
            _weaponDescription = _manager.References.Weapons[weaponItemDescription.WeaponId];
            WeaponView weaponView = _manager.References.WeaponViews[_weaponDescription.Id];
            _contentView = _manager.References.ContentViews["dps_panel"];
            _arguments = new Arguments();
            _arguments.AddEntity("character", _player.Character);

            ResourceCollection resources = _player.Get<ResourceCollection>("resources");
            _arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("target", null);

            int index = 0;
            foreach (KeyValuePair<string, KeyValuePair<float, float>> stat in weaponView.Stats)
            {
                Stats[index].Init(_manager, baseStack, tempStack, stat.Key);
                index++;
            }

            while (index < Stats.Count)
            {
                Stats[index].Dispose();
                index++;
            }

            UpdateDpsAmount();
            Attach();
        }

        // PORTED_RVA: 0x4db75f8
        private void Attach()
        {
            if (_tempStack != null)
            {
                _tempStack.SlotsChanged += OnSlotsChanged;
            }
        }

        // PORTED_RVA: 0x4db7688
        private void Detach()
        {
            if (_tempStack != null)
            {
                _tempStack.SlotsChanged -= OnSlotsChanged;
            }
        }

        // PORTED_RVA: 0x4db7718
        private void OnSlotsChanged(WeaponInventoryStack stack)
        {
            UpdateDpsAmount();
        }

        // PORTED_RVA: 0x4db750c
        private void UpdateDpsAmount()
        {
            DpsPanel.SetSafeActive(true);
            DpsLabel.text = LocalizationManager.GetTermTranslation(_contentView.Name);
            DpsAmount.text = GetDps().ToString();
        }

        // PORTED_RVA: 0x4db771c
        private int GetDps()
        {
            Dictionary<string, IWeaponStatAmount> statAmounts = _player.References.WeaponStatAmounts;
            float attackSpeed = AttackSpeedCalculate(_player, _weaponDescription, statAmounts["attack_speed"], _tempStack);
            float damage = statAmounts["damage"].Generate(_player, _weaponDescription, _tempStack);
            float critChance = statAmounts["critical_chance"].Generate(_player, _weaponDescription, _tempStack);
            float critDamage = statAmounts["critical_damage"].Generate(_player, _weaponDescription, _tempStack);
            float dps = attackSpeed * damage + critChance * attackSpeed * damage * (critDamage - 1f);
            return float.IsPositiveInfinity(dps) ? int.MinValue : (int)dps;
        }

        // PORTED_RVA: 0x4db7a2c
        private static float AttackSpeedCalculate(Player player, WeaponDescription weaponDescription, IWeaponStatAmount weaponSpeedAmount, WeaponInventoryStack weaponStack)
        {
            IResource speedModifier = player.Character.Stats["attack_speed_modifier"];
            float weaponSpeed = weaponSpeedAmount.Generate(player, weaponDescription, weaponStack);
            double modifier = speedModifier.GetAmount();
            float totalSpeed = (float)(modifier * weaponSpeed);
            return 1f / (weaponDescription.AttackDamageTime / totalSpeed + weaponDescription.AttackEndingTime / totalSpeed);
        }

        // PORTED_RVA: 0x4db7c4c
        public override void Dispose()
        {
            Detach();
            foreach (WeaponStatController stat in Stats)
            {
                stat.Dispose();
            }
        }

        // PORTED_RVA: 0x4db7d88
        public WeaponStatsController()
        {
        }
    }
}
