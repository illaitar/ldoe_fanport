// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LootObjectResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class LootObjectResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607cb84
        public LootObjectResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
