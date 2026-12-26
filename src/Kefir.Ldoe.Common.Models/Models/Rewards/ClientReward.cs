// PORTED_CLASS: Models.Rewards.ClientReward
using Framework.Legacy.Core.DescriptionReader;

namespace Models.Rewards
{
    public class ClientReward : EmptyReward
    {
        // PORTED_RVA: 0x8ad78f0
        public ClientReward(IDescriptionReader reader)
            : base(reader)
        {
        }
    }
}
