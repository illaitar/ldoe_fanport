// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.ReputationRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation
{
    [RequireComponent(typeof(ReputationRewardCellContainer))]
    public sealed class ReputationRewardCell : RewardCell
    {
        private ReputationRewardCellContainer _rewardContainer;

        // PORTED_RVA: 0x4f60d1c
        protected override void OnInit()
        {
            _rewardContainer = _container as ReputationRewardCellContainer;
        }

        // PORTED_RVA: 0x4f60d94
        public void Setup(ReputationRewardViewType rewardType)
        {
            _rewardContainer.SetRewardType(rewardType);
        }

        // PORTED_RVA: 0x4f60dd8
        public void UpdateStates(ReputationRewardLockState lockState)
        {
            _rewardContainer.SetLockState(lockState);
        }

        // PORTED_RVA: 0x4f60e1c
        public void PlayAnimation(RewardCellAnimationType rewardCellAnimationType)
        {
            _rewardContainer.PlayAnimation(rewardCellAnimationType);
        }

        // PORTED_RVA: 0x4f60f20
        protected override void ShowTooltip(SingleRewardInfo info)
        {
            if (_manager.References.ShopDotaGachasDescriptions.ContainsKey(info.Id))
            {
                ShowGachaTooltip(info);
                return;
            }
            ShowBaseTooltip(info);
        }

        // PORTED_RVA: 0x4f60fb8
        private void ShowGachaTooltip(SingleRewardInfo info)
        {
            Dictionary<string, object> args = new Dictionary<string, object>
            {
                { "gacha", info.Id }
            };
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("rewards_gacha_info", args));
        }

        // PORTED_RVA: 0x4f6110c
        public ReputationRewardCell()
        {
        }
    }
}
