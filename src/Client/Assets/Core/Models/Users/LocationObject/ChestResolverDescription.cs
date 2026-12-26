// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ChestResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class ChestResolverDescription : LootObjectResolverDescription
    {
        // PORTED_RVA: 0x6070504
        public ChestResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }
    }
}
