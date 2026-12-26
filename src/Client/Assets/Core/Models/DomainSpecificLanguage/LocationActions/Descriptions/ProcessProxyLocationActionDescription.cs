// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ProcessProxyLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ProcessProxyLocationActionDescription : ProxyLocationActionDescription
    {
        public float Duration
        {
            // PORTED_RVA: 0x45e13b4
            get;
        }

        public string AnalyticsCategory
        {
            // PORTED_RVA: 0x45e13bc
            get;
        }

        public string AnalyticsAction
        {
            // PORTED_RVA: 0x45e13c4
            get;
        }

        // PORTED_RVA: 0x45e13cc
        public ProcessProxyLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Duration = descrNode.GetFloat("duration");
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
            AnalyticsAction = descrNode.GetString("analytics_action", string.Empty);
        }
    }
}
