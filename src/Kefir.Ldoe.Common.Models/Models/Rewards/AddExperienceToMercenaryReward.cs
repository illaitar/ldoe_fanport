// PORTED_CLASS: Models.Rewards.AddExperienceToMercenaryReward
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.RewardResult;

namespace Models.Rewards
{
    public class AddExperienceToMercenaryReward : SyncReward
    {
        // PORTED_RVA: 0x8aec4c4
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8aec4cc
        public long ExperienceAmount { get; }

        // PORTED_RVA: 0x8ad70a8
        public AddExperienceToMercenaryReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.TryGetNode("mercenary").AsString();
            ExperienceAmount = reader.TryGetNode("experience").AsLong();
        }

        // PORTED_RVA: 0x8aec4d4
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (mercenary.IsLeft)
            {
                return EmptyRewardResult.Unsuccessful;
            }
            mercenary.AsRight.ExperienceResource.Amount += ExperienceAmount;
            return EmptyRewardResult.Successul;
        }
    }
}
