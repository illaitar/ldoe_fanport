// PORTED_CLASS: Assets.Core.Models.Location.BumpersZoneDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using RoadGenerator;

namespace Assets.Core.Models.Location
{
    public sealed class BumpersZoneDescription : ZoneDescription
    {
        // PORTED_RVA: 0x5d0bf78
        public RoadType RoadType { get; set; }

        // PORTED_RVA: 0x5d0bf88
        public BumpersZoneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RoadType = descrNode.GetEnum<RoadType>("road_type", null).AssertIsTrue("Road type is not specified '{0}'", id);
        }

        // PORTED_RVA: 0x5d0c1a0
        public BumpersZoneDescription(string id)
            : base(id)
        {
        }
    }
}
