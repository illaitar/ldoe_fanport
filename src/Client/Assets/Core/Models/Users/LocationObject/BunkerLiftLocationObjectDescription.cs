// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.BunkerLiftLocationObjectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class BunkerLiftLocationObjectDescription : LocationObjectDescription
    {
        // PORTED_RVA: 0x606fd44
        public IDictionary<string, object> DescriptionNode { get; }

        // PORTED_RVA: 0x606fd4c
        public BunkerLiftLocationObjectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DescriptionNode = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("description_node"));
        }
    }
}
