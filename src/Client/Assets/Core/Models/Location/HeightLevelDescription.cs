// PORTED_CLASS: Assets.Core.Models.Location.HeightLevelDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class HeightLevelDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d09020
        // PORTED_RVA: 0x5d09028
        public string Key { get; set; }

        // PORTED_RVA: 0x5d09030
        // PORTED_RVA: 0x5d09038
        public sbyte Height { get; set; }

        // PORTED_RVA: 0x5d09040
        public HeightLevelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Height = (sbyte)descrNode.GetInt("height", 0);
        }

        // PORTED_RVA: 0x5d09110
        public HeightLevelDescription()
            : base(string.Empty, null)
        {
        }
    }
}
