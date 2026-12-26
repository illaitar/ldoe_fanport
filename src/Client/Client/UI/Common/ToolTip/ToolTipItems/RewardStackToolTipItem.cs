// PORTED_CLASS: Client.UI.Common.ToolTip.ToolTipItems.RewardStackToolTipItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Client.UI.Common.ToolTip.ToolTipItems
{
    public class RewardStackToolTipItem : IToolTipItem
    {
        private readonly SingleRewardInfo _rewardInfo;

        // PORTED_RVA: 0x48ecd44
        public RewardStackToolTipItem(SingleRewardInfo rewardInfo)
        {
            _rewardInfo = rewardInfo;
        }

        // PORTED_RVA: 0x48ed290
        public void ShowToolTip(TooltipModelView tooltipModelView, Vector3 position, Vector3 offset)
        {
            tooltipModelView.ShowRewardTooltip(_rewardInfo, position, offset);
        }
    }
}
