// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TriggerNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TriggerNodeConditionDescription : BehaviourNodeConditionDescription<TriggerNodeCondition>
    {
        // PORTED_RVA: 0x46cb82c
        public string Trigger { get; }

        // PORTED_RVA: 0x46cb834
        public TriggerNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Trigger = descrNode.GetString("trigger", string.Empty);
        }
    }
}
