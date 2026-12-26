// PORTED_CLASS: Assets.Core.Models.LocationEvent.SingleLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class SingleLocationEventDescription : LocationEventDescription
    {
        private readonly double _delay;
        private readonly ILocationEventActionDescription _action;

        // PORTED_RVA: 0x5ceae20
        public double Delay => _delay;

        // PORTED_RVA: 0x5ceae28
        public ILocationEventActionDescription Action => _action;

        // PORTED_RVA: 0x5cea1ec
        public SingleLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _delay = descrNode.GetDouble("delay", 1.0);
            _action = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("action"));
        }
    }
}
