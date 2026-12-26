// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OpenShopPackReward
using System.Collections.Generic;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class OpenShopPackReward : Reward
    {
        // PORTED_RVA: 0x47075ec
        public string ShopPackId { get; }

        // PORTED_RVA: 0x47075f4
        public string AnalyticsId { get; }

        // PORTED_RVA: 0x47075fc
        public string Source { get; }

        // PORTED_RVA: 0x4707604
        public OpenShopPackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ShopPackId = descrNode.GetString("shop_pack_id", "");
            AnalyticsId = descrNode.GetString("analytics_id", "");
            Source = descrNode.GetString("source", "");
        }

        // PORTED_RVA: 0x4707708
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop").OpenShopPackDialog(ShopPackId, AnalyticsId, Source);
            return new EmptyRewardResult(Type);
        }
    }
}
