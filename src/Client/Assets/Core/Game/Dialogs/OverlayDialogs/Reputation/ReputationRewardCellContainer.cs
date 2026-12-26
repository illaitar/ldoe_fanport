// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    public sealed class ReputationRewardCellContainer : RewardCellContainer
    {
        [SerializeField]
        private StateElementBase _rewardLockState;
        [SerializeField]
        private StateElementBase _rewardTypeState;
        [SerializeField]
        private Animation _animation;

        // PORTED_RVA: 0x4f60dbc
        public void SetRewardType(ReputationRewardViewType rewardType)
        {
            _rewardTypeState.State = (int)rewardType;
        }

        // PORTED_RVA: 0x4f60e00
        public void SetLockState(ReputationRewardLockState lockState)
        {
            _rewardLockState.State = (int)lockState;
        }

        // PORTED_RVA: 0x4f60e30
        public void PlayAnimation(RewardCellAnimationType animationType)
        {
            string animationName = animationType switch
            {
                RewardCellAnimationType.SelectBestReward => "ReputationReward",
                RewardCellAnimationType.AchieveInfiniteReward => "ReputationRewardDropAnimation",
                _ => throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null)
            };
            _animation.Play(animationName);
        }

        // PORTED_RVA: 0x4f61114
        public ReputationRewardCellContainer()
        {
        }
    }
}
