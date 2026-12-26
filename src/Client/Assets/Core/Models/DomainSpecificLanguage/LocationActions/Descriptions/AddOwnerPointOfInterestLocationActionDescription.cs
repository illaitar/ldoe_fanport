// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AddOwnerPointOfInterestLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AddOwnerPointOfInterestLocationActionDescription : LocationActionDescriptionBase
    {
        public string PointId
        {
            // PORTED_RVA: 0x45d60dc
            get;
        }

        // PORTED_RVA: 0x45d60e4
        public AddOwnerPointOfInterestLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PointId = descrNode.GetString("point_id", string.Empty);
        }
    }
}
