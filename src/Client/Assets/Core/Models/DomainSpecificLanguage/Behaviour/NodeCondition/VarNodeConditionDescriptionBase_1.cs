// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.VarNodeConditionDescriptionBase`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class VarNodeConditionDescriptionBase<T> : BehaviourNodeConditionDescription<T>
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x7ee731c
        public string Key { get; }

        // PORTED_RVA: 0x7ee7324
        public double Value { get; }

        // PORTED_RVA: 0x7ee732c
        protected VarNodeConditionDescriptionBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Value = descrNode.GetDouble("value", 0.0);
        }
    }
}
