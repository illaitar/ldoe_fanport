// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.GetOnAtvLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class GetOnAtvLocationActionDescription : DelayLocationActionDescription
    {
        public string HitProxyId
        {
            // PORTED_RVA: 0x45dca90
            get;
        }

        public string ActionOnDelayComplete
        {
            // PORTED_RVA: 0x45dca98
            get;
        }

        // PORTED_RVA: 0x45dcaa0
        public GetOnAtvLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HitProxyId = descrNode.GetString("hit_proxy_id", string.Empty);
            ActionOnDelayComplete = descrNode.GetString("action_on_delay_complete", "drive_atv");
        }
    }
}
