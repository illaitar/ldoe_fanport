// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationRewardsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class LocationRewardsContainer : MonoBehaviour
    {
        public enum RewardsType
        {
            Guaranteed = 0,
            Optional = 1,
            EncounterCompletion = 2,
            RequiredEquipment = 3,
            BossKill = 4,
        }

        private enum RewardsAvailabilityState
        {
            NotAvailable = 0,
            Available = 1,
        }

        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private Transform _guaranteedRewardsRoot;

        [SerializeField]
        private Transform _optionalRewardsRoot;

        [SerializeField]
        private CustomText _defaultDescription;

        [SerializeField]
        private ScrollRect _scroll;

        [SerializeField]
        private StateElementBase _guaranteedRewardsAvailabilityState;

        [SerializeField]
        private StateElementBase _optionalRewardsAvailabilityState;

        [SerializeField]
        private GameObject _encountersQuestGO;

        [SerializeField]
        private GameObject _encountersRequiredEquipmentGO;

        [SerializeField]
        private GameObject _encountersBossRewardsGO;

        [SerializeField]
        private Transform _encountersQuestRoot;

        [SerializeField]
        private Transform _encountersRequiredEquipmentRoot;

        [SerializeField]
        private Transform _encountersBossRewardsRoot;

        // PORTED_RVA: 0x5006e58
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x5006e64
        public void SetRewardsAvailability(bool isGuaranteedAvailable, bool isOptionalAvailable, string defaultRewardsDescriptionTerm)
        {
            _guaranteedRewardsAvailabilityState.State = (int)(isGuaranteedAvailable ? RewardsAvailabilityState.Available : RewardsAvailabilityState.NotAvailable);
            _optionalRewardsAvailabilityState.State = (int)(isOptionalAvailable ? RewardsAvailabilityState.Available : RewardsAvailabilityState.NotAvailable);
            _defaultDescription.text = !string.IsNullOrEmpty(defaultRewardsDescriptionTerm)
                ? LocalizationManager.GetTermTranslation(defaultRewardsDescriptionTerm)
                : string.Empty;
        }

        // PORTED_RVA: 0x5006f68
        public void SetEncountersRewardsAvailability(bool isQuestActive, bool isEquipmentActive)
        {
            _encountersQuestGO.SetSafeActive(isQuestActive);
            _encountersRequiredEquipmentGO.SetSafeActive(isEquipmentActive);
        }

        // PORTED_RVA: 0x5006f9c
        public void SetEncountersBossRewardsAvailability(bool isBossRewardsActive)
        {
            _encountersBossRewardsGO.SetSafeActive(isBossRewardsActive);
        }

        // PORTED_RVA: 0x5006fa8
        public RewardCell CreateRewardCell(RewardCell rewardCellPrefab, RewardsType rewardsType)
        {
            Transform parent = rewardsType switch
            {
                RewardsType.Guaranteed => _guaranteedRewardsRoot,
                RewardsType.Optional => _optionalRewardsRoot,
                RewardsType.EncounterCompletion => _encountersQuestRoot,
                RewardsType.BossKill => _encountersBossRewardsRoot,
                _ => _encountersRequiredEquipmentRoot,
            };
            return Instantiate(rewardCellPrefab, parent);
        }

        // PORTED_RVA: 0x5007074
        public void DestroyRewardCell(RewardCell rewardCell)
        {
            Destroy(rewardCell.gameObject);
        }

        // PORTED_RVA: 0x50070e8
        public void ResetScroll()
        {
            _scroll.normalizedPosition = Vector2.one;
        }

        // PORTED_RVA: 0x5007144
        public LocationRewardsContainer()
        {
        }
    }
}
