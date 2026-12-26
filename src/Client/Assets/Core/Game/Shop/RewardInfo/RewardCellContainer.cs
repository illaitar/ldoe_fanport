// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using System;
using System.Globalization;
using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.ElementalDamageRules;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RewardCellContainer : MonoBehaviour, IElementalAttackModifierContainer
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        protected CustomText _amount;
        [SerializeField]
        private GameObject CountGradient;
        [Space]
        [SerializeField]
        private StateElementBase _typeState;
        [SerializeField]
        private StateElementBase _claimStatus;
        [SerializeField]
        private StateElementBase _rarityState;
        [Space]
        [SerializeField]
        private GameObject _glowGo;
        [SerializeField]
        private StateElementBase _petRank;
        [SerializeField]
        private StateElementBase _mercenaryState;
        [Space]
        [SerializeField]
        private StateGameObject _elementalAttackModifierEnabledState;
        [SerializeField]
        private Image _elementalAttackModifierIcon;
        [Space]
        [SerializeField]
        private GameObject _weaponSlotsGo;
        [SerializeField]
        private CustomText _weaponSlots;
        [SerializeField]
        private GameObject _dropChanceGo;
        [SerializeField]
        private CustomText _dropChance;
        [SerializeField]
        private StateCustomTextColor _dropChanceTextColorState;
        [Space]
        [SerializeField]
        private CustomText _catRank;
        [Space]
        [SerializeField]
        private bool _alwaysShowAmount;

        // PORTED_RVA: 0x48f3dd0
        public Image Icon => _icon;

        // PORTED_RVA: 0x48f295c
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x48f2c6c
        public void SetType(RewardType rewardType)
        {
            if (_typeState == null)
            {
                return;
            }

            switch (rewardType)
            {
                case RewardType.Common:
                    _typeState.State = 0;
                    break;
                case RewardType.Premium:
                    _typeState.State = 1;
                    break;
                case RewardType.BluePrint:
                    _typeState.State = 2;
                    break;
                case RewardType.BluePrintBundle:
                    _typeState.State = 3;
                    break;
                case RewardType.Currency:
                    _typeState.State = 4;
                    break;
                case RewardType.RewardsBundle:
                    _typeState.State = 0;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(rewardType), rewardType, null);
            }
        }

        // PORTED_RVA: 0x48f3324
        public void SetClaimStatus(RewardClaimStatus claimStatus)
        {
            if (_claimStatus == null)
            {
                return;
            }

            switch (claimStatus)
            {
                case RewardClaimStatus.LockedPremium:
                    _claimStatus.State = 0;
                    break;
                case RewardClaimStatus.LockedCommon:
                    _claimStatus.State = 1;
                    break;
                case RewardClaimStatus.Available:
                    _claimStatus.State = 2;
                    break;
                case RewardClaimStatus.AvailableForClaim:
                    _claimStatus.State = 3;
                    break;
                case RewardClaimStatus.Taken:
                    _claimStatus.State = 4;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(claimStatus), claimStatus, null);
            }
        }

        // PORTED_RVA: 0x48f2968
        public void SetIcon(Sprite sprite)
        {
            _icon.sprite = sprite;
        }

        // PORTED_RVA: 0x48f2980
        public void SetAmount(double amount, bool showCountGradient = false)
        {
            _amount.text = Math.Round(amount).ToString(CultureInfo.InvariantCulture);
            bool showAmount = amount > 1.0 || _alwaysShowAmount;
            _amount.gameObject.SetSafeActive(showAmount);
            if (CountGradient != null)
            {
                CountGradient.gameObject.SetSafeActive(showAmount && showCountGradient);
            }
        }

        // PORTED_RVA: 0x48f2b40
        public void SetRarity(int rarity)
        {
            if (_rarityState != null)
            {
                _rarityState.State = rarity;
            }
        }

        // PORTED_RVA: 0x48f31fc
        public void SetWeaponSlots(string modules)
        {
            if (_weaponSlots != null)
            {
                _weaponSlots.text = modules;
            }
        }

        // PORTED_RVA: 0x48f316c
        public void SetActiveWeaponSlots(bool isActive)
        {
            if (_weaponSlotsGo != null)
            {
                _weaponSlotsGo.SetSafeActive(isActive);
            }
        }

        // PORTED_RVA: 0x48f2d84
        public void SetPetRank(bool isAvailable, int rankAmount = 0)
        {
            if (_petRank != null)
            {
                _petRank.State = isAvailable ? rankAmount : 0;
            }
        }

        // PORTED_RVA: 0x48f2ef8
        public void SetDropChance(float dropChance, int rarity)
        {
            if (_dropChance != null && _dropChanceGo != null)
            {
                _dropChanceGo.SetSafeActive(dropChance > 0f);
                _dropChance.text = string.Format("{0}%", (float)Math.Round(dropChance, 2));
                if (_dropChanceTextColorState != null)
                {
                    _dropChanceTextColorState.State = rarity;
                }
            }
        }

        // PORTED_RVA: 0x48f2bdc
        public void SetGlow(bool isGlow)
        {
            if (_glowGo != null)
            {
                _glowGo.SetSafeActive(isGlow);
            }
        }

        // PORTED_RVA: 0x48f3dd8
        public void SetElementalModifierActive(bool isActive)
        {
            if (_elementalAttackModifierEnabledState != null)
            {
                _elementalAttackModifierEnabledState.State = isActive ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x48f3e74
        public void SetElementalModifierSpriteItem(Sprite spriteItem)
        {
            if (_elementalAttackModifierIcon != null)
            {
                _elementalAttackModifierIcon.sprite = spriteItem;
            }
        }

        // PORTED_RVA: 0x48f3f0c
        public void SetElementalModifierDescription(string description)
        {
        }

        // PORTED_RVA: 0x48f30d0
        public void SetMercenaryState(bool isMercenary)
        {
            if (_mercenaryState != null)
            {
                _mercenaryState.State = isMercenary ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x48f2e28
        public void SetCatRank(string rank)
        {
            if (_catRank == null)
            {
                return;
            }

            bool empty = string.IsNullOrEmpty(rank);
            _catRank.gameObject.SetSafeActive(!empty);
            if (!empty)
            {
                _catRank.text = rank;
            }
        }

        // PORTED_RVA: 0x48f3f10
        public RewardCellContainer()
        {
        }
    }
}
