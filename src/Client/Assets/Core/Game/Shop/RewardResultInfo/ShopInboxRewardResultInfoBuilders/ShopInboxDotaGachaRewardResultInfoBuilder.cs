// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxDotaGachaRewardResultInfoBuilder
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public class ShopInboxDotaGachaRewardResultInfoBuilder : ShopInboxRewardResultInfoBuilder
    {
        // PORTED_RVA: 0x48c1668
        public ShopInboxDotaGachaRewardResultInfoBuilder(References references)
            : base(references)
        {
        }

        // PORTED_RVA: 0x48c3638
        public override SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult)
        {
            ShopDotaGachaViewDescription view = _references.ShopDotaGachasViewDescriptions[rewardResult.ItemId];
            return new SingleRewardResultInfo(
                view.Id,
                view.InboxSprite,
                rewardResult.Amount,
                view.Name,
                view.Description,
                view.Material);
        }
    }
}
