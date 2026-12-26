// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.StaticTransportLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class StaticTransportLocationActionDescription : DelayLocationActionDescription
    {
        public string IncomingState
        {
            // PORTED_RVA: 0x45e5130
            get;
        }

        // PORTED_RVA: 0x45e5138
        public StaticTransportLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IncomingState = descrNode.GetString("incoming_state");
        }
    }
}
