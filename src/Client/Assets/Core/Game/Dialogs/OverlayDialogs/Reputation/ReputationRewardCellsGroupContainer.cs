// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardCellsGroupContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationRewardCellsGroupContainer : MonoBehaviour
    {
        [SerializeField]
        private CustomText _levelAmount;
        [SerializeField]
        private StateElementBase _rewardLockState;
        [SerializeField]
        private StateElementBase _rewardTypeState;
        [SerializeField]
        private StateElementBase _rewardPremiumState;
        [Space]
        [SerializeField]
        private ReputationRewardCell[] _availableRewardCells;

        // PORTED_RVA: 0x4f61cc0
        // PORTED_RVA: 0x4f61cc8
        [field: SerializeField]
        public RewardProgressAnimationContainer RewardProgressAnimationContainer { get; private set; }

        // PORTED_RVA: 0x4f61690
        public IReadOnlyList<(ReputationRewardCell, SingleRewardInfo)> GetFirstAvailableCells(IReadOnlyList<SingleRewardInfo> rewardInfos)
        {
            return _availableRewardCells
                .Where(cell => !cell.InitedController)
                .Take(rewardInfos.Count)
                .Select((cell, index) => (cell, rewardInfos[index]))
                .ToList();
        }

        // PORTED_RVA: 0x4f61944
        public void SetLevel(int levelIndex)
        {
            _levelAmount.SetText((levelIndex + 1).ToString());
        }

        // PORTED_RVA: 0x4f61674
        public void SetRewardType(ReputationRewardViewType rewardType)
        {
            _rewardTypeState.State = (int)rewardType;
        }

        // PORTED_RVA: 0x4f61b14
        public void SetLockState(ReputationRewardLockState lockState)
        {
            _rewardLockState.State = (int)lockState;
        }

        // PORTED_RVA: 0x4f61b30
        public void SetPremiumState(ReputationRewardPremiumState premiumState)
        {
            _rewardPremiumState.State = (int)premiumState;
        }

        // PORTED_RVA: 0x4f61cd8
        public ReputationRewardCellsGroupContainer()
        {
        }
    }
}
