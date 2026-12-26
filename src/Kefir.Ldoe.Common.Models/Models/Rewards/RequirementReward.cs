// PORTED_CLASS: Models.Rewards.RequirementReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Requirements;
using Models.RewardResult;

namespace Models.Rewards
{
    public class RequirementReward : SyncReward, IWrappedReward
    {
        // PORTED_RVA: 0x8af0bb0
        public ISyncRequirement Requirement { get; }

        // PORTED_RVA: 0x8af0bb8
        public ISyncReward Reward { get; }

        // PORTED_RVA: 0x8ad5658
        public RequirementReward(IDescriptionReader reader)
            : base(reader)
        {
            Requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            Reward = reader.GetNode("reward").Build<ISyncReward>();
        }

        // PORTED_RVA: 0x8af0bc0
        public override IRewardResult Award(IEntityContext context)
        {
            if (!Requirement.Check(context))
            {
                return EmptyRewardResult.Unsuccessful;
            }
            return Reward.Award(context);
        }

        // PORTED_RVA: 0x8af0d50
        public override bool IsOwned(IEntityContext context)
        {
            return Reward.IsOwned(context);
        }
    }
}
