// PORTED_CLASS: Assets.Core.Models.Location.HidingObjectsSettings
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class HidingObjectsSettings
    {
        // PORTED_RVA: 0x5cf4720
        public bool Active { get; }
        // PORTED_RVA: 0x5cf4728
        public List<string> Materials { get; }

        // PORTED_RVA: 0x5cf4730
        public HidingObjectsSettings(IDictionary<string, object> descrNode)
        {
            Active = descrNode.GetBool("active", false);
            Materials = descrNode.GetStringList("materials");
        }
    }
}
