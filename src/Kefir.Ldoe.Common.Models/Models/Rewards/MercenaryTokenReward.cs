// PORTED_CLASS: Models.Rewards.MercenaryTokenReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.RewardResult;

namespace Models.Rewards
{
    public class MercenaryTokenReward : SyncReward
    {
        // PORTED_RVA: 0x8af0564
        public string TokenId { get; }

        // PORTED_RVA: 0x8af056c
        public int Amount { get; }

        // PORTED_RVA: 0x8ad6e24
        public MercenaryTokenReward(IDescriptionReader reader)
            : base(reader)
        {
            TokenId = reader.TryGetNode("token").AsString();
            Amount = reader.TryGetNode("amount").AsInt();
        }

        // PORTED_RVA: 0x8af0574
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            return mercenaries.AddTokens(TokenId, Amount).IsLeft
                ? EmptyRewardResult.Unsuccessful
                : EmptyRewardResult.Successul;
        }
    }
}
