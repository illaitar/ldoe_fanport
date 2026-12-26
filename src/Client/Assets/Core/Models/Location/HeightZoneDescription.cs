// PORTED_CLASS: Assets.Core.Models.Location.HeightZoneDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class HeightZoneDescription : ZoneDescription
    {
        // PORTED_RVA: 0x5d0c238
        // PORTED_RVA: 0x5d0c240
        public sbyte HeightStep { get; set; }

        // PORTED_RVA: 0x5d0c248
        // PORTED_RVA: 0x5d0c250
        public byte Order { get; set; }

        // PORTED_RVA: 0x5d0c258
        public HeightZoneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HeightStep = (sbyte)descrNode.GetInt("height_step", 0);
            Order = (byte)descrNode.GetInt("order", 0);
        }

        // PORTED_RVA: 0x5d0c304
        public HeightZoneDescription(string id)
            : base(id)
        {
        }
    }
}
