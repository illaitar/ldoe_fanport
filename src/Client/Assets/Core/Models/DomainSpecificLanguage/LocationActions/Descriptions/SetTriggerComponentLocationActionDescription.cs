// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SetTriggerComponentLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SetTriggerComponentLocationActionDescription : LocationActionDescriptionBase
    {
        public string ComponentId
        {
            // PORTED_RVA: 0x45e2d48
            get;
        }

        public bool Value
        {
            // PORTED_RVA: 0x45e2d50
            get;
        }

        // PORTED_RVA: 0x45e2d58
        public SetTriggerComponentLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ComponentId = descrNode.GetString("component_id");
            Value = descrNode.GetBool("value", true);
        }
    }
}
