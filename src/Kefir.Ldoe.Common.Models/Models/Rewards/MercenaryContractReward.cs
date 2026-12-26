// PORTED_CLASS: Models.Rewards.MercenaryContractReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.RewardResult;

namespace Models.Rewards
{
    public class MercenaryContractReward : SyncReward
    {
        // PORTED_RVA: 0x8aef6fc
        public string MercenaryContractId { get; }

        // PORTED_RVA: 0x8ad7750
        public MercenaryContractReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryContractId = reader.TryGetNode("id").AsString();
        }

        // PORTED_RVA: 0x8aef704
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            return mercenaries.AddContract(MercenaryContractId).IsLeft
                ? EmptyRewardResult.Unsuccessful
                : EmptyRewardResult.Successul;
        }
    }
}
