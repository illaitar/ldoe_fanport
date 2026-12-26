// PORTED_CLASS: Assets.Core.Models.Location.SimpleZoneDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Location
{
    public sealed class SimpleZoneDescription : ZoneDescription
    {
        // PORTED_RVA: 0x5d0ca90
        public SimpleZoneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5d0ca94
        public SimpleZoneDescription(string id)
            : base(id)
        {
        }
    }
}
