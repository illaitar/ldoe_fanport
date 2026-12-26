// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CompositeProxyLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CompositeProxyLocationActionDescription : ProxyLocationActionDescription
    {
        public List<string> LocationActionIds
        {
            // PORTED_RVA: 0x45da168
            get;
        }

        // PORTED_RVA: 0x45da170
        public CompositeProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationActionIds = descrNode.GetStringList("location_action_ids");
        }
    }
}
