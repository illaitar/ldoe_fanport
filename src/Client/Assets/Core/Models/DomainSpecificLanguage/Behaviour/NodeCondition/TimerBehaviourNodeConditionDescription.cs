// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TimerBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TimerBehaviourNodeConditionDescription : PoolableBehaviourNodeConditionDescription<TimerBehaviourNodeCondition>
    {
        // PORTED_RVA: 0x46cb090
        public List<float> TimeRange { get; }

        // PORTED_RVA: 0x46cb098
        public TimerBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TimeRange = descrNode.GetFloatList("time_range");
        }
    }
}
