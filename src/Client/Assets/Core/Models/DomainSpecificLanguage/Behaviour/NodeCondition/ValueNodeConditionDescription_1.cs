// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.ValueNodeConditionDescription`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class ValueNodeConditionDescription<T> : BehaviourNodeConditionDescription<T>, IValueNodeConditionDescription
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x7d76e7c
        public double Value { get; }

        // PORTED_RVA: 0x7d76e84
        protected ValueNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Value = descrNode.GetDouble("value", 0.0);
        }
    }
}
