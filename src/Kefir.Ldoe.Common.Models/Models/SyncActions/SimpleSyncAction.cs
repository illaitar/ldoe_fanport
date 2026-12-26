// PORTED_CLASS: Models.SyncActions.SimpleSyncAction
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Models.Prices;
using Models.Requirements;
using Models.Rewards;

namespace Models.SyncActions
{
    public class SimpleSyncAction : Identified, ISyncAction, IIdentified
    {
        private readonly ISyncRequirement Requirement;

        // PORTED_RVA: 0x8a94264
        public ISyncPrice Price { get; }

        // PORTED_RVA: 0x8a9426c
        public ISyncReward Reward { get; }

        // PORTED_RVA: 0x8a94274
        public SimpleSyncAction(IDescriptionReader reader)
            : base(reader.Id)
        {
            Requirement = reader.TryGetNode("requirement").Build<ISyncRequirement>();
            Price = reader.TryGetNode("price").Build<ISyncPrice>();
            Reward = reader.TryGetNode("reward").Build<ISyncReward>();
        }
    }
}
