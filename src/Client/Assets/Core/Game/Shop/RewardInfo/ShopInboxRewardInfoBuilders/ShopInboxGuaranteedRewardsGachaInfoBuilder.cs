// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.ShopInboxGuaranteedRewardsGachaInfoBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    public class ShopInboxGuaranteedRewardsGachaInfoBuilder : ShopInboxRewardInfoBuilder
    {
        // PORTED_RVA: 0x48f5158
        public ShopInboxGuaranteedRewardsGachaInfoBuilder(GameManager gameManager)
            : base(gameManager)
        {
        }

        // PORTED_RVA: 0x48f515c
        public override SingleRewardInfo Build(ShopInboxReward reward)
        {
            ShopInboxItemDescription itemDesc = _references.ShopInboxItemsDescription.Items[reward.StackId];
            ShopDotaGachaViewDescription viewDesc = _references.ShopDotaGachasViewDescriptions[itemDesc.StackId];
            int amount = reward.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(viewDesc.Id, viewDesc.InboxSprite, amount, viewDesc.Name, viewDesc.Description, "material_Store");
            info.SetViewId(reward.ViewId);
            info.SetRarity(reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(reward.AdditionalData.GetInt("weight", 0));
            return info;
        }
    }
}
