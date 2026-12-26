// PORTED_CLASS: Models.Rewards.BoostMercenaryExperienceReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.RewardResult;

namespace Models.Rewards
{
    public class BoostMercenaryExperienceReward : SyncReward
    {
        // PORTED_RVA: 0x8aed3c8
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8aed3d0
        public int BoostAmount { get; }

        // PORTED_RVA: 0x8ad74cc
        public BoostMercenaryExperienceReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.TryGetNode("mercenary").AsString();
            BoostAmount = reader.TryGetNode("boost").AsInt();
        }

        // PORTED_RVA: 0x8aed3d8
        public BoostMercenaryExperienceReward(string mercenaryId, int boostAmount)
            : base("boost_mercenary_experience")
        {
            MercenaryId = mercenaryId;
            BoostAmount = boostAmount;
        }

        // PORTED_RVA: 0x8aed484
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (mercenary.IsLeft)
            {
                return EmptyRewardResult.Unsuccessful;
            }
            mercenary.AsRight.ExperienceResource.AddBoost(BoostAmount);
            return EmptyRewardResult.Successul;
        }
    }
}
