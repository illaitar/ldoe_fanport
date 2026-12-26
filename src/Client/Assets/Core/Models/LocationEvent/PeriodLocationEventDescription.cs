// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodLocationEventDescription : LocationEventDescription
    {
        protected readonly IAmount _period;
        protected readonly ILocationEventActionDescription _action;

        // PORTED_RVA: 0x5ce9808
        public IAmount Period => _period;

        // PORTED_RVA: 0x5ce9810
        public ILocationEventActionDescription Action => _action;

        // PORTED_RVA: 0x5ce9678
        public PeriodLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _period = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("period", (object)1) });
            _action = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("action"));
        }
    }
}
