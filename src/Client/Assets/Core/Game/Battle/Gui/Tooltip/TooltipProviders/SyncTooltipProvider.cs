// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders.SyncTooltipProvider
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders
{
    public class SyncTooltipProvider : TooltipProvider
    {
        private readonly TooltipModelView _tooltipModelView;

        // PORTED_RVA: 0x4c951a0
        public SyncTooltipProvider(GameManager gameManager) : base(gameManager)
        {
            _tooltipModelView = gameManager.ModelView.TooltipModelView;
        }

        // PORTED_RVA: 0x4c951f0
        public override void ShowTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            _tooltipModelView.ShowSyncTooltip(rewardInfo, position, offset);
        }

        // PORTED_RVA: 0x4c95208
        public override void HideTooltip()
        {
            _tooltipModelView.HideTooltip();
        }
    }
}
