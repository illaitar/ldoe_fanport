// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.LocationResourcesNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class LocationResourcesNodeConditionDescription : BehaviourNodeConditionDescription<LocationResourcesNodeCondition>
    {
        // PORTED_RVA: 0x46c4614
        // PORTED_RVA: 0x46c461c
        public HashSet<string> Resources { get; private set; }

        // PORTED_RVA: 0x46c4624
        public LocationResourcesNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Resources = new HashSet<string>(descrNode.GetStringList("resources"));
        }
    }
}
