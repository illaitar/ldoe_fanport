// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxRewardResultInfoBuilder
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public abstract class ShopInboxRewardResultInfoBuilder : IShopInboxRewardResultInfoBuilder
    {
        protected readonly References _references;

        // PORTED_RVA: 0x48c3608
        protected ShopInboxRewardResultInfoBuilder(References references)
        {
            _references = references;
        }

        public abstract SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult);
    }
}
