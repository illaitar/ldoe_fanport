// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders.StandardTooltipProvider
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.Tooltip.TooltipProviders
{
    public class StandardTooltipProvider : TooltipProvider
    {
        // PORTED_RVA: 0x4c94f94
        public StandardTooltipProvider(GameManager gameManager) : base(gameManager)
        {
        }

        // PORTED_RVA: 0x4c94ff4
        public override void ShowTooltip(SingleRewardInfo rewardInfo, Vector3 position, Vector3 offset)
        {
            if (rewardInfo.InventoryStack != null)
            {
                _gameManager.ModelView.TooltipModelView.ShowStackTooltipByTag(rewardInfo.InventoryStack, position, offset);
                return;
            }

            if (_gameManager.References.InventoryStacks.ContainsKey(rewardInfo.Id))
            {
                _gameManager.ModelView.TooltipModelView.ShowStackTooltipByTag(rewardInfo.Id, position, offset);
                return;
            }

            _gameManager.ModelView.TooltipModelView.ShowTooltip(rewardInfo.Name, rewardInfo.Description, position, offset);
        }

        // PORTED_RVA: 0x4c95174
        public override void HideTooltip()
        {
            _gameManager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
