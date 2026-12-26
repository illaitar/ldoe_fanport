// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationHasPointConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationHasPointConditionDescription : BehaviourNodeConditionDescription<LocationHasPointNodeCondition>
    {
        // PORTED_RVA: 0x46c3154
        public string PointId { get; }

        // PORTED_RVA: 0x46c315c
        public LocationHasPointConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PointId = descrNode.GetString("point_id", string.Empty);
        }
    }
}
