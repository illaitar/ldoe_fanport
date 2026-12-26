// PORTED_CLASS: Models.Resources.ConsumableRewardResourceDescription
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Resource;

namespace Models.Resources
{
    public class ConsumableRewardResourceDescription : ResourceDescription, IConsumableRewardResourceDescription, IResourceDescription, ITyped, IIdentified
    {
        private readonly bool WarmUp;

        // PORTED_RVA: 0x8af4b04
        public long Period { get; }

        // PORTED_RVA: 0x8af4b0c
        public string RandomId { get; }

        // PORTED_RVA: 0x8af4b14
        public IList<int> TotalRewardRange { get; }

        // PORTED_RVA: 0x8af4b1c
        public IList<int> OnceRewardRange { get; }

        // PORTED_RVA: 0x8ada348
        public ConsumableRewardResourceDescription(string id, string type, long period, string randomId, IList<int> totalRewardRange, IList<int> onceRewardRange, bool warmup)
            : base(id, type)
        {
            Period = period;
            RandomId = randomId;
            TotalRewardRange = totalRewardRange;
            OnceRewardRange = onceRewardRange;
            WarmUp = warmup;
        }
    }
}
