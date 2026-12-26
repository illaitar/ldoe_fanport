// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.ShopInboxGachaRewardInfoBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    internal class ShopInboxGachaRewardInfoBuilder : ShopInboxRewardInfoBuilder
    {
        // PORTED_RVA: 0x48f4f5c
        public ShopInboxGachaRewardInfoBuilder(GameManager gameManager)
            : base(gameManager)
        {
        }

        // PORTED_RVA: 0x48f4f60
        public override SingleRewardInfo Build(ShopInboxReward reward)
        {
            ShopInboxItemDescription itemDesc = _references.ShopInboxItemsDescription.Items[reward.StackId];
            ShopGachaViewDescription viewDesc = _references.ShopGachasViewDescriptions[itemDesc.StackId];
            int amount = reward.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(viewDesc.Id, viewDesc.BigSprite, amount, viewDesc.Name, null);
            info.SetViewId(reward.ViewId);
            info.SetRarity(reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(reward.AdditionalData.GetInt("weight", 0));
            return info;
        }
    }
}
