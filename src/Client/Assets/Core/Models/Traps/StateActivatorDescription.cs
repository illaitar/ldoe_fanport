// PORTED_CLASS: Assets.Core.Models.Traps.StateActivatorDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Traps
{
    public class StateActivatorDescription : TrapDescription
    {
        public string State { get; private set; }
        public HashSet<string> AvatarsFilter { get; private set; }

        // PORTED_RVA: 0x5b80ce4
        public StateActivatorDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            State = descrNode.GetString("state", "");
            AvatarsFilter = new HashSet<string>(descrNode.GetStringList("avatars"));
        }
    }
}
