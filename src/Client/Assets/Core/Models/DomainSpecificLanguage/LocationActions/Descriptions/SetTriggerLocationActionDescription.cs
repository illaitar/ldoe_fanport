// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SetTriggerLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SetTriggerLocationActionDescription : LocationActionDescriptionBase
    {
        public string TriggerId
        {
            // PORTED_RVA: 0x45e2e28
            get;
            // PORTED_RVA: 0x45e2e30
            private set;
        }

        public bool State
        {
            // PORTED_RVA: 0x45e2e38
            get;
            // PORTED_RVA: 0x45e2e40
            private set;
        }

        // PORTED_RVA: 0x45e2e48
        public SetTriggerLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TriggerId = descrNode.GetString("trigger_id");
            State = descrNode.GetBool("state");
        }
    }
}
