// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DoesntIntersectWithObstacleBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DoesntIntersectWithObstacleBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<DoesntIntersectWithObstacleBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46bf860
        public string[] ObstacleLayers { get; }

        // PORTED_RVA: 0x46bf868
        public float Height { get; }

        // PORTED_RVA: 0x46bf870
        public DoesntIntersectWithObstacleBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ObstacleLayers = descrNode.GetStringList("obstacle_layers").ToArray();
            Height = descrNode.GetFloat("height", 0.6f);
        }
    }
}
