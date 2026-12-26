// PORTED_CLASS: Client.UI.Common.RewardCustomStats.RewardCustomStatsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponStatAmount;
using Assets.Core.Models.WeaponStatAmount.View;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using I2.Loc;
using UnityEngine;

namespace Client.UI.Common.RewardCustomStats
{
    public class RewardCustomStatsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IReadOnlyList<IRewardCustomStatView> _statList;
        private readonly List<RewardCustomStatViewDescription> _statsDescription;
        private readonly SingleRewardInfo _rewardInfo;
        private readonly StatsViewSettings _settings;
        private readonly HashSet<string> _weaponStatsToDraw;

        // PORTED_RVA: 0x4a12e88
        public RewardCustomStatsController(
            GameManager manager,
            IReadOnlyList<IRewardCustomStatView> statList,
            SingleRewardInfo rewardInfo,
            List<RewardCustomStatViewDescription> statsDescription,
            StatsViewSettings settings,
            HashSet<string> weaponStatsToDraw)
        {
            _manager = manager;
            _statList = statList;
            _statsDescription = statsDescription;
            _rewardInfo = rewardInfo;
            _weaponStatsToDraw = weaponStatsToDraw;
            _settings = settings;
        }

        // PORTED_RVA: 0x4a12f20
        protected override void OnActivate()
        {
            UpdateStats();
        }

        // PORTED_RVA: 0x4a13118
        private void SetAdditionalStats(int startStatViewIndex = 0)
        {
            for (int i = startStatViewIndex; i < _statList.Count; i++)
            {
                int descIndex = i - startStatViewIndex;
                if (descIndex >= _statsDescription.Count)
                {
                    break;
                }
                RewardCustomStatViewDescription desc = _statsDescription[descIndex];
                Sprite icon = string.IsNullOrEmpty(desc.Icon) ? null : _manager.LoadManager.GetSprite(desc.Icon);
                string text = LocalizationManager.GetTermTranslation(desc.Text);
                double firstValue = (desc.ShowOldValue ? desc.OldValue : desc.Value).Generate(_manager.Player, _manager.EntityContext.Arguments);
                double secondValue = desc.ShowOldValue ? desc.Value.Generate(_manager.Player, _manager.EntityContext.Arguments) : 0d;
                _statList[i].UpdateStatValues(
                    text,
                    firstValue.ToString(CultureInfo.InvariantCulture),
                    icon,
                    secondValue.ToString(CultureInfo.InvariantCulture),
                    desc.ShowOldValue);
            }
        }

        // PORTED_RVA: 0x4a12f24
        private void UpdateStats()
        {
            int startIndex = 0;
            if (_manager.References.Weapons.TryGetValue(_rewardInfo.Id, out WeaponDescription weaponDescription))
            {
                if (_settings.DrawWeaponStats)
                {
                    startIndex = DrawWeaponStats(weaponDescription);
                }
            }
            else if (_rewardInfo.PreviewDescription3D is WeaponRewardPreviewViewDescription weaponPreview &&
                     _manager.References.Weapons.TryGetValue(weaponPreview.Stack, out WeaponDescription previewWeaponDescription))
            {
                if (_settings.DrawWeaponStats)
                {
                    startIndex = DrawWeaponStats(previewWeaponDescription);
                }
            }
            else if (_manager.References.InventoryStacks.TryGetValue(_rewardInfo.Id, out InventoryStackDescription stackDescription) &&
                     stackDescription is PetBoxInventoryStackDescription petBoxStackDescription &&
                     _settings.DrawPetStats)
            {
                startIndex = DrawPetStats(petBoxStackDescription);
            }
            SetAdditionalStats(startIndex);
        }

        // PORTED_RVA: 0x4a136bc
        private int DrawPetStats(PetBoxInventoryStackDescription petBoxStackDescription)
        {
            return TryToDrawPetRank(petBoxStackDescription, 0) ? 1 : 0;
        }

        // PORTED_RVA: 0x4a136d4
        private bool TryToDrawPetRank(PetBoxInventoryStackDescription petBoxStackDescription, int ViewIndex)
        {
            if (_statList.Count < ViewIndex)
            {
                return false;
            }
            int rank = (int)petBoxStackDescription.RankAmount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            _statList[ViewIndex].UpdateRankValues(LocalizationManager.GetTermTranslation("puppy_rank_label"), rank);
            return true;
        }

        // PORTED_RVA: 0x4a13624
        private int DrawWeaponStats(WeaponDescription weaponDescription)
        {
            int index = 0;
            if (TryToDrawDamageStat(weaponDescription, index))
            {
                index++;
            }
            if (TryToDrawAttackSpeedStat(weaponDescription, index))
            {
                index++;
            }
            if (TryToDrawAttackRangeStat(weaponDescription, index))
            {
                index++;
            }
            if (TryToDrawCriticalDamageStat(weaponDescription, index))
            {
                index++;
            }
            if (TryToDrawCriticalChanceStat(weaponDescription, index))
            {
                index++;
            }
            return index;
        }

        // PORTED_RVA: 0x4a139dc
        private bool TryToDrawDamageStat(WeaponDescription weaponDescription, int viewIndex)
        {
            if (!_weaponStatsToDraw.Contains("damage"))
            {
                return false;
            }
            if (_statList.Count < viewIndex)
            {
                return false;
            }
            IWeaponStatAmountView statView = _manager.References.WeaponStatAmountsView["damage"];
            string title = LocalizationManager.GetTermTranslation(statView.Name);
            Sprite icon = _manager.LoadManager.GetSprite(statView.Icon);
            IWeaponStatAmount statAmount = _manager.References.WeaponStatAmounts["damage"];
            float rawValue = statAmount.Generate(_manager.Player, weaponDescription, _rewardInfo.InventoryStack);
            int roundedValue = (int)Math.Round(rawValue);
            _statList[viewIndex].UpdateWeaponValues(icon, title, roundedValue.ToString());
            return true;
        }

        // PORTED_RVA: 0x4a13f48
        private bool TryToDrawAttackSpeedStat(WeaponDescription weaponDescription, int viewIndex)
        {
            if (!_weaponStatsToDraw.Contains("attack_speed"))
            {
                return false;
            }
            if (_statList.Count < viewIndex)
            {
                return false;
            }
            IWeaponStatAmountView statView = _manager.References.WeaponStatAmountsView["attack_speed"];
            string title = LocalizationManager.GetTermTranslation(statView.Name);
            Sprite icon = _manager.LoadManager.GetSprite(statView.Icon);
            IWeaponStatAmount statAmount = _manager.References.WeaponStatAmounts["attack_speed"];
            float speed = statAmount.Generate(_manager.Player, weaponDescription, _rewardInfo.InventoryStack);
            float value = 1f / (weaponDescription.AttackDamageTime / speed + weaponDescription.AttackEndingTime / speed);
            string formatted = string.Format("{0:F1}", value);
            _statList[viewIndex].UpdateWeaponValues(icon, title, formatted);
            return true;
        }

        // PORTED_RVA: 0x4a1444c
        private bool TryToDrawAttackRangeStat(WeaponDescription weaponDescription, int viewIndex)
        {
            if (!_weaponStatsToDraw.Contains("attack_range"))
            {
                return false;
            }
            if (_statList.Count < viewIndex)
            {
                return false;
            }
            IWeaponStatAmountView statView = _manager.References.WeaponStatAmountsView["attack_range"];
            Sprite icon = _manager.LoadManager.GetSprite(statView.Icon);
            string title = LocalizationManager.GetTermTranslation(statView.Name);
            string value = weaponDescription.GetStat("attack_range", _manager.Player).ToString(CultureInfo.InvariantCulture);
            _statList[viewIndex].UpdateWeaponValues(icon, title, value);
            return true;
        }

        // PORTED_RVA: 0x4a14860
        private bool TryToDrawCriticalDamageStat(WeaponDescription weaponDescription, int viewIndex)
        {
            if (!_weaponStatsToDraw.Contains("critical_damage"))
            {
                return false;
            }
            if (_statList.Count < viewIndex)
            {
                return false;
            }
            IWeaponStatAmountView statView = _manager.References.WeaponStatAmountsView["critical_damage"];
            string title = LocalizationManager.GetTermTranslation(statView.Name);
            Sprite icon = _manager.LoadManager.GetSprite(statView.Icon);
            float value = weaponDescription.GetStat("critical_damage", _manager.Player) * 100f;
            string formatted = string.Format("{0}%", value);
            _statList[viewIndex].UpdateWeaponValues(icon, title, formatted);
            return true;
        }

        // PORTED_RVA: 0x4a14c84
        private bool TryToDrawCriticalChanceStat(WeaponDescription weaponDescription, int viewIndex)
        {
            if (!_weaponStatsToDraw.Contains("critical_chance"))
            {
                return false;
            }
            if (_statList.Count < viewIndex)
            {
                return false;
            }
            IWeaponStatAmountView statView = _manager.References.WeaponStatAmountsView["critical_chance"];
            string title = LocalizationManager.GetTermTranslation(statView.Name);
            Sprite icon = _manager.LoadManager.GetSprite(statView.Icon);
            float value = weaponDescription.GetStat("critical_chance", _manager.Player) * 100f;
            string formatted = string.Format("{0}%", value);
            _statList[viewIndex].UpdateWeaponValues(icon, title, formatted);
            return true;
        }

        // PORTED_RVA: 0x4a150a8
        protected override void OnDeactivate()
        {
        }
    }
}
