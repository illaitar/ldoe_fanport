// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TransportDriverLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TransportDriverLocationActionDescription : LocationActionDescriptionBase
    {
        public string InnerActionId
        {
            // PORTED_RVA: 0x45e6838
            get;
            // PORTED_RVA: 0x45e6840
            private set;
        }

        // PORTED_RVA: 0x45e6848
        public TransportDriverLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InnerActionId = descrNode.GetString("inner_action_id");
        }
    }
}
