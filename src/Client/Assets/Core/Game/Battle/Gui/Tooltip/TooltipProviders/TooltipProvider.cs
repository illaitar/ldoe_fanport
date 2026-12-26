// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders.TooltipProvider
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders
{
    public abstract class TooltipProvider : ITooltipProvider
    {
        protected readonly GameManager _gameManager;

        // PORTED_RVA: 0x4c94fc4
        protected TooltipProvider(GameManager gameManager)
        {
            _gameManager = gameManager;
        }

        public abstract void ShowTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset);

        public abstract void HideTooltip();
    }
}
