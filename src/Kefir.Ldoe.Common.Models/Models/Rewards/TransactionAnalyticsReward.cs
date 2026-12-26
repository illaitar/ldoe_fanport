// PORTED_CLASS: Models.Rewards.TransactionAnalyticsReward
using System;
using Framework.Legacy.Core.DescriptionReader;
using Models.Amounts;
using Models.Model.Analytics;
using Models.RewardResult;

namespace Models.Rewards
{
    public class TransactionAnalyticsReward : SyncReward
    {
        private readonly string _category;
        private readonly string _action;
        private readonly string _label;
        private readonly ISyncAmount _amount;

        // PORTED_RVA: 0x8ad66b4
        public TransactionAnalyticsReward(IDescriptionReader reader)
            : base(reader)
        {
            _category = reader.GetNode("category").AsString();
            _action = reader.TryGetNode("action").AsString(string.Empty);
            _label = reader.TryGetNode("label").AsString(string.Empty);
            _amount = reader.GetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8af22c0
        public override IRewardResult Award(IEntityContext context)
        {
            if (context is VipPointsRewardContext vipContext && !string.IsNullOrEmpty(vipContext.ShopActionId))
            {
                int amount = (int)_amount.Get(context);
                if (amount > 0)
                {
                    AnalyticsResourceHistoryContainer history = context.Entity.Get<AnalyticsResourceHistoryContainer>("resource_history");
                    ResourceStoryPointModel point = new ResourceStoryPointModel(Guid.NewGuid().ToString(), context.Entity, _category, _action, _label, vipContext.ShopActionId, amount);
                    history.AddProperty(point);
                    return EmptyRewardResult.Successul;
                }
            }
            return EmptyRewardResult.Unsuccessful;
        }
    }
}
