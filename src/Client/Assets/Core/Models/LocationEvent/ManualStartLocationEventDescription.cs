// PORTED_CLASS: Assets.Core.Models.LocationEvent.ManualStartLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class ManualStartLocationEventDescription : LocationEventDescription
    {
        public ILocationEventActionDescription Action { get; }

        // PORTED_RVA: 0x5ce8ee0
        public ManualStartLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Action = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("action"));
        }
    }
}
