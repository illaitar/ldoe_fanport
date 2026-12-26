// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxSpecialBoxRewardResultInfoBuilder
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public class ShopInboxSpecialBoxRewardResultInfoBuilder : ShopInboxRewardResultInfoBuilder
    {
        // PORTED_RVA: 0x48c1698
        public ShopInboxSpecialBoxRewardResultInfoBuilder(References references)
            : base(references)
        {
        }

        // PORTED_RVA: 0x48c3884
        public override SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult)
        {
            ShopGachaViewDescription view = _references.ShopGachasViewDescriptions[rewardResult.ItemId];
            return new SingleRewardResultInfo(
                view.Id,
                view.InboxSprite,
                rewardResult.Amount,
                view.Name,
                view.RewardsDescription,
                view.Material);
        }
    }
}
