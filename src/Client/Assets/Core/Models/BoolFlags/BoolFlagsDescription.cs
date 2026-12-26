// PORTED_CLASS: Assets.Core.Models.BoolFlags.BoolFlagsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.BoolFlags
{
    public class BoolFlagsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5f38efc
        // PORTED_RVA: 0x5f38f04
        public IList<string> Flags { get; private set; }

        // PORTED_RVA: 0x5f38f0c
        public BoolFlagsDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Flags = descrNode.GetStringList("flags");
        }
    }
}
