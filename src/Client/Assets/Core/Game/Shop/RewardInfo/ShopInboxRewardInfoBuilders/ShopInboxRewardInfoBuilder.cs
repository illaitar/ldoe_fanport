// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders.ShopInboxRewardInfoBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders
{
    public abstract class ShopInboxRewardInfoBuilder : IShopInboxRewardInfoBuilder
    {
        protected readonly GameManager _manager;
        protected readonly References _references;

        // PORTED_RVA: 0x48f4af8
        protected ShopInboxRewardInfoBuilder(GameManager manager)
        {
            _manager = manager;
            _references = manager.References;
        }

        public abstract SingleRewardInfo Build(ShopInboxReward reward);
    }
}
