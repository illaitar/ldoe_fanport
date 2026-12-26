// PORTED_CLASS: Assets.Core.Models.LocationEvent.RequirementElseLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class RequirementElseLocationEventDescription : RequirementLocationEventDescription
    {
        private readonly ILocationEventActionDescription _elseAction;

        // PORTED_RVA: 0x5cea710
        public ILocationEventActionDescription ElseAction => _elseAction;

        // PORTED_RVA: 0x5cea53c
        public RequirementElseLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _elseAction = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("else_action"));
        }
    }
}
