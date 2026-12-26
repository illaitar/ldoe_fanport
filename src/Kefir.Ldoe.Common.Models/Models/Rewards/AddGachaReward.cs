// PORTED_CLASS: Models.Rewards.AddGachaReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Ecs.Collection;
using Models.Amounts;
using Models.Model.Gacha;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddGachaReward : SyncReward
    {
        // PORTED_RVA: 0x8aecca8
        public string GachaId { get; }

        // PORTED_RVA: 0x8aeccb0
        public ISyncAmount Amount { get; }

        // PORTED_RVA: 0x8ad7eb4
        public AddGachaReward(IDescriptionReader reader)
            : base(reader)
        {
            GachaId = reader.TryGetNode("gacha").AsString();
            Amount = reader.TryGetNode("amount").Build<ISyncAmount>();
        }

        // PORTED_RVA: 0x8aeccb8
        public override IRewardResult Award(IEntityContext context)
        {
            int amount = (int)Amount.Get(context);
            IGacha gacha = context.Entity.Get<ICollectionModel<IGacha>>("gachas")[GachaId];
            gacha.Add(amount, context.Entity.Context.Timers.Now);
            return EmptyRewardResult.Successul;
        }
    }
}
