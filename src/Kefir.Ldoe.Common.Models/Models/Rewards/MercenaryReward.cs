// PORTED_CLASS: Models.Rewards.MercenaryReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.RewardResult;

namespace Models.Rewards
{
    public class MercenaryReward : SyncReward
    {
        // PORTED_RVA: 0x8af00b0
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8af00b8
        public ISyncReward ExchangeReward { get; }

        // PORTED_RVA: 0x8ad6b70
        public MercenaryReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.TryGetNode("mercenary").AsString();
            ExchangeReward = reader.TryGetNode("exchange_reward").Build<ISyncReward>();
        }

        // PORTED_RVA: 0x8af00c0
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            if (mercenaries.AddMercenary(MercenaryId).IsLeft)
            {
                return ExchangeReward.Award(context);
            }
            return EmptyRewardResult.Successul;
        }

        // PORTED_RVA: 0x8af03c4
        public override bool IsOwned(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            return mercenaries.ContainsProperty(MercenaryId);
        }
    }
}
