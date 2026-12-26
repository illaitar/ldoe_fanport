// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.InstantGetOnTransportLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class InstantGetOnTransportLocationActionDescription : LocationActionDescriptionBase
    {
        public string HitProxyId
        {
            // PORTED_RVA: 0x45dd9d4
            get;
        }

        public string DriveActionId
        {
            // PORTED_RVA: 0x45dd9dc
            get;
        }

        // PORTED_RVA: 0x45dd9e4
        public InstantGetOnTransportLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HitProxyId = descrNode.GetString("hit_proxy_id", string.Empty);
            DriveActionId = descrNode.GetString("drive_action_id", "drive_bike");
        }
    }
}
