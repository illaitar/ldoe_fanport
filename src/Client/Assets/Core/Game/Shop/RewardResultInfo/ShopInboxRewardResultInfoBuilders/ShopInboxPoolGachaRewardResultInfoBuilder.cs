// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders.ShopInboxPoolGachaRewardResultInfoBuilder
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Shop.ShopInboxItem;
using Client.Models.References;

namespace Assets.Core.Game.Shop.RewardResultInfo.ShopInboxRewardResultInfoBuilders
{
    public class ShopInboxPoolGachaRewardResultInfoBuilder : ShopInboxRewardResultInfoBuilder
    {
        // PORTED_RVA: 0x48c16c8
        public ShopInboxPoolGachaRewardResultInfoBuilder(References references)
            : base(references)
        {
        }

        // PORTED_RVA: 0x48c3708
        public override SingleRewardResultInfo Build(ShopInboxRewardResult rewardResult)
        {
            if (_references.ShopInboxItemsDescription.Items.TryGetValue(rewardResult.ItemId, out ShopInboxItemDescription itemDescription) &&
                _references.ShopPoolGachasViewDescriptions.TryGetValue(itemDescription.StackId, out ShopPoolGachaViewDescription gachaView))
            {
                return new SingleRewardResultInfo(
                    gachaView.Id,
                    gachaView.InboxSprite,
                    rewardResult.Amount,
                    gachaView.Name,
                    gachaView.Description,
                    "material_Store");
            }
            return new SingleRewardResultInfo(string.Empty, string.Empty, 0.0, string.Empty, string.Empty);
        }
    }
}
