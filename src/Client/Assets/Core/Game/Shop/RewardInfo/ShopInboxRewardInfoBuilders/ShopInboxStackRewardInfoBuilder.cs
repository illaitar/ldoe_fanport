// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.ShopInboxStackRewardInfoBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    public class ShopInboxStackRewardInfoBuilder : ShopInboxRewardInfoBuilder
    {
        // PORTED_RVA: 0x48f5588
        public ShopInboxStackRewardInfoBuilder(GameManager gameManager)
            : base(gameManager)
        {
        }

        // PORTED_RVA: 0x48f558c
        public override SingleRewardInfo Build(ShopInboxReward reward)
        {
            ShopInboxItemDescription itemDesc = _references.ShopInboxItemsDescription.Items[reward.StackId];
            InventoryStackView stackView = _references.InventoryStackViews[itemDesc.StackId];
            int amount = reward.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, amount, stackView.Name, stackView.Description);
            info.SetViewId(reward.ViewId);
            info.SetInventoryStack(reward.GetInventoryStack(_manager.Player, _manager.EntityContext.Arguments));
            info.SetRarity(reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(reward.AdditionalData.GetInt("weight", 0));
            info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, reward.StackId));
            info.SetPreview3D(PreviewHelper.Get3dPreviewDescription(_references, reward.StackId));
            info.SetAdditionalData(reward.AdditionalData);
            return info;
        }
    }
}
