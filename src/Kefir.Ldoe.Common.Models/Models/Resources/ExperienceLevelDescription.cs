// PORTED_CLASS: Models.Resources.ExperienceLevelDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Models.Rewards;

namespace Models.Resources
{
    public class ExperienceLevelDescription : Identified
    {
        // PORTED_RVA: 0x8af4b24
        public ISyncReward Reward { get; }

        // PORTED_RVA: 0x8af4b2c
        public int ExperienceAmount { get; }

        // PORTED_RVA: 0x8ad2344
        public ExperienceLevelDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            ExperienceAmount = reader.GetNode("experience").AsInt();
            Reward = reader.TryGetNode("reward").Build<ISyncReward>();
        }
    }
}
