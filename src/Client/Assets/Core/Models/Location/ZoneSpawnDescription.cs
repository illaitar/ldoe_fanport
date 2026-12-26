// PORTED_CLASS: Assets.Core.Models.Location.ZoneSpawnDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class ZoneSpawnDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0cac8
        // PORTED_RVA: 0x5d0cad0
        public string Name { get; set; }
        // PORTED_RVA: 0x5d0cad8
        // PORTED_RVA: 0x5d0cae0
        public string Behaviour { get; set; }
        // PORTED_RVA: 0x5d0cae8
        // PORTED_RVA: 0x5d0caf0
        public int Weight { get; set; }

        // PORTED_RVA: 0x5d0c8d8
        public ZoneSpawnDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Behaviour = descrNode.GetString("behaviour", string.Empty);
            Weight = descrNode.GetInt("weight", 0);
        }

        // PORTED_RVA: 0x5d0caf8
        public ZoneSpawnDescription()
            : base(string.Empty, null)
        {
        }
    }
}
