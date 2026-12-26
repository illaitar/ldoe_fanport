// PORTED_CLASS: Models.Rewards.MercenaryExperienceReward
using System;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.Resources;
using Models.RewardResult;

namespace Models.Rewards
{
    public class MercenaryExperienceReward : SyncReward
    {
        // PORTED_RVA: 0x8aef9d0
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8aef9d8
        public int ExperienceAmount { get; }

        // PORTED_RVA: 0x8ad84a8
        public MercenaryExperienceReward(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.TryGetNode("mercenary").AsString();
            ExperienceAmount = reader.TryGetNode("experience").AsInt();
        }

        // PORTED_RVA: 0x8aef9e0
        public MercenaryExperienceReward(string mercenaryId, int experienceAmount)
            : base("mercenary_experience")
        {
            MercenaryId = mercenaryId;
            ExperienceAmount = experienceAmount;
        }

        // PORTED_RVA: 0x8aefa68
        public override IRewardResult Award(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            if (mercenary.IsLeft)
            {
                return EmptyRewardResult.Unsuccessful;
            }
            IMercenary target = mercenary.AsRight;
            ExperienceResource exp = target.ExperienceResource;
            int maxExp = exp.Description.Levels[exp.MaximumLevel].ExperienceAmount;
            int currentExp = (int)exp.Amount;
            target.ExperienceResource.Amount += Math.Min(maxExp - currentExp, ExperienceAmount);
            return EmptyRewardResult.Successul;
        }
    }
}
