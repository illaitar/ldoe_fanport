// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxStackRewardResultInfoBuilder
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public class ShopInboxStackRewardResultInfoBuilder : ShopInboxRewardResultInfoBuilder
    {
        // PORTED_RVA: 0x48c16f8
        public ShopInboxStackRewardResultInfoBuilder(References references)
            : base(references)
        {
        }

        // PORTED_RVA: 0x48c3954
        public override SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult)
        {
            InventoryStackView view = _references.InventoryStackViews[rewardResult.ItemId];
            return new SingleRewardResultInfo(
                view.Id,
                view.Sprite,
                rewardResult.Amount,
                view.Name,
                view.Description);
        }
    }
}
