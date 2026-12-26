// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.WrappedBehaviourNodeConditionDescription`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class WrappedBehaviourNodeConditionDescription<T> : PoolableBehaviourNodeConditionDescription<T>
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x810eaf8
        public IBehaviourNodeConditionDescription Condition { get; }

        // PORTED_RVA: 0x810e94c
        protected WrappedBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> conditionNode = descrNode.GetNode("condition");
            Condition = FactoryManager.Factory.Build<IBehaviourNodeConditionDescription>(conditionNode.GetString("type", string.Empty), null, conditionNode);
        }
    }
}
