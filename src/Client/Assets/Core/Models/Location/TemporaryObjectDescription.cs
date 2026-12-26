// PORTED_CLASS: Assets.Core.Models.Location.TemporaryObjectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class TemporaryObjectDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0bf00
        // PORTED_RVA: 0x5d0bf08
        public string Guid { get; set; }

        // PORTED_RVA: 0x5d0a8dc
        public TemporaryObjectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Guid = descrNode.GetString("guid", string.Empty);
        }

        // PORTED_RVA: 0x5d0bf10
        public TemporaryObjectDescription()
            : base(string.Empty, null)
        {
        }
    }
}
