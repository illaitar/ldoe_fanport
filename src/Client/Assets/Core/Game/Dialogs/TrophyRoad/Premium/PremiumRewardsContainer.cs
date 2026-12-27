// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumRewardsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumRewardsContainer : MonoBehaviour
    {
        private enum RewardsLayoutState
        {
            NotEmpty = 0,
            Empty = 1,
        }

        public PremiumRewardsListAdapter OsaAdapter;
        [SerializeField]
        private StateElementBase _rewardsLayoutState;
        [SerializeField]
        private CustomText _emptyRewardsLabel;
        [Space]
        [SerializeField]
        private GameObject _leftArrow;
        [SerializeField]
        private GameObject _rightArrow;

        // PORTED_RVA: 0x4e102ec
        public void SetRewardsLayoutState(bool isEmptyRewards, string emptyRewardsLabelTerm)
        {
            _rewardsLayoutState.State = (int)(isEmptyRewards ? RewardsLayoutState.Empty : RewardsLayoutState.NotEmpty);
            _emptyRewardsLabel.text = LocalizationManager.GetTermTranslation(emptyRewardsLabelTerm);
        }

        // PORTED_RVA: 0x4e103ac
        public void SetActiveLeftArrow(bool isActive)
        {
            _leftArrow.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4e103b8
        public void SetActiveRightArrow(bool isActive)
        {
            _rightArrow.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x4e103c4
        public PremiumRewardsContainer()
        {
        }
    }
}
