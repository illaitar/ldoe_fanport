// PORTED_CLASS: Models.Rewards.RandomWeightReward.WeightReward
using Framework.Legacy.Core.DescriptionReader;
using Models.Amounts;
using Models.Requirements;

namespace Models.Rewards.RandomWeightReward
{
    public class WeightReward : IWeightReward
    {
        // PORTED_RVA: 0x8af33b4
        public ISyncRequirement Requirement { get; }

        // PORTED_RVA: 0x8af33bc
        public ISyncReward Reward { get; }

        // PORTED_RVA: 0x8af33c4
        public ISyncAmount Weight { get; }

        // PORTED_RVA: 0x8af26d4
        public WeightReward(IDescriptionReader reader)
        {
            Weight = reader.GetNode("weight").Build<ISyncAmount>();
            Requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            Reward = reader.GetNode("reward").Build<ISyncReward>();
        }
    }
}
