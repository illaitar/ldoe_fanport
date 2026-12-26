// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RideLocationTransportLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RideLocationTransportLocationActionDescription : LocationActionDescriptionBase
    {
        public string LocationAction
        {
            // PORTED_RVA: 0x45e2384
            get;
        }

        public string Transport
        {
            // PORTED_RVA: 0x45e238c
            get;
        }

        // PORTED_RVA: 0x45e2394
        public RideLocationTransportLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LocationAction = descrNode.GetString("location_action");
            Transport = descrNode.GetString("transport");
        }
    }
}
