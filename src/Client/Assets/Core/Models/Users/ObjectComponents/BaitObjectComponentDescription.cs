// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.BaitObjectComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class BaitObjectComponentDescription : LocationSbyteObjectComponentDescription
    {
        // PORTED_RVA: 0x5fadeb4
        public string PointName { get; }

        // PORTED_RVA: 0x5fadebc
        public string ActivatedTriggerComponentId { get; }

        // PORTED_RVA: 0x5fadec4
        public IDictionary<string, object> Avatars { get; }

        // PORTED_RVA: 0x5fadecc
        public BaitObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ActivatedTriggerComponentId = descrNode.GetString("activated_trigger_component_id", "activated");
            PointName = descrNode.GetString("point_name", string.Empty);
            Avatars = RawNodeDetacher.DetachRawNode(descrNode.GetNode("avatars"));
        }
    }
}
