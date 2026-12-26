// PORTED_CLASS: Models.Rewards.AddBattlerTransportReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddBattlerTransportReward : SyncReward
    {
        // PORTED_RVA: 0x8aebe30
        public string TransportId { get; }

        // PORTED_RVA: 0x8ad8168
        public AddBattlerTransportReward(IDescriptionReader reader)
            : base(reader)
        {
            TransportId = reader.TryGetNode("transport").AsString();
        }

        // PORTED_RVA: 0x8aebff0
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            return mercenaries.TransportCollection.Add(TransportId).IsLeft
                ? EmptyRewardResult.Unsuccessful
                : EmptyRewardResult.Successul;
        }
    }
}
