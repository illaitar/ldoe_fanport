// PORTED_CLASS: Assets.Core.Models.Location.CrossroadDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class CrossroadDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d08c58
        // PORTED_RVA: 0x5d08c60
        public string Addressable { get; set; }

        // PORTED_RVA: 0x5d08c68
        // PORTED_RVA: 0x5d08c70
        public string MaskAddressable { get; set; }

        // PORTED_RVA: 0x5d08c78
        // PORTED_RVA: 0x5d08c80
        public float Size { get; set; }

        // PORTED_RVA: 0x5d08c88
        public CrossroadDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Addressable = descrNode.GetString("addressable", string.Empty);
            MaskAddressable = descrNode.GetString("mask_addressable", string.Empty);
            Size = descrNode.GetFloat("size", 0f);
        }

        // PORTED_RVA: 0x5d08d98
        public CrossroadDescription()
            : base(string.Empty, null)
        {
        }
    }
}
