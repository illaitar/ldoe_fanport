// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectFurnitureBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectFurnitureBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DetectFurnitureBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bd388
        public List<string> Buildings { get; }

        // PORTED_RVA: 0x46bd390
        public DetectFurnitureBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Buildings = descrNode.GetStringList("buildings");
        }
    }
}
