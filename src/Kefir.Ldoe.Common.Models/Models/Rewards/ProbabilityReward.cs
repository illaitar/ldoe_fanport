// PORTED_CLASS: Models.Rewards.ProbabilityReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Amounts;
using Models.Requirements;
using Models.RewardResult;

namespace Models.Rewards
{
    public class ProbabilityReward : SyncReward, IWrappedReward
    {
        // PORTED_RVA: 0x8af0844
        public ISyncAmount Probability { get; }

        // PORTED_RVA: 0x8af084c
        public ISyncRequirement Requirement { get; }

        // PORTED_RVA: 0x8af0854
        public ISyncReward Reward { get; }

        // PORTED_RVA: 0x8ad5260
        public ProbabilityReward(IDescriptionReader reader)
            : base(reader)
        {
            Probability = reader.GetNode("probability").Build<ISyncAmount>();
            Requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            Reward = reader.GetNode("reward").Build<ISyncReward>();
        }

        // PORTED_RVA: 0x8af085c
        public override IRewardResult Award(IEntityContext context)
        {
            if (!Requirement.Check(context))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            if (Probability.Get(context) < context.Random.NextDouble())
            {
                return EmptyRewardResult.Unsuccessful;
            }
            return Reward.Award(context);
        }

        // PORTED_RVA: 0x8af0b04
        public override bool IsOwned(IEntityContext context)
        {
            return Reward.IsOwned(context);
        }
    }
}
