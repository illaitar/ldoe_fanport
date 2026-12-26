// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PoolableBehaviourNodeConditionDescription`1
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class PoolableBehaviourNodeConditionDescription<T> : TypedDescription, IBehaviourNodeConditionDescription, ITypedDescription, IDescription, IIdentified, ITyped, ICreateBehaviourNodeCondition
        where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x76fff6c
        protected PoolableBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x76fff74
        public IBehaviourNodeCondition GetNodeCondition()
        {
            IBehaviourNodeCondition condition = NodeConditionPool.GetNode<T>(this);
            condition.SetDescription(this);
            return condition;
        }

        // PORTED_RVA: 0x7700068
        public void ReleaseNodeCondition(IBehaviourNodeCondition node)
        {
            NodeConditionPool.ReleaseNode(node);
            node.SetDescription(null);
        }

        // PORTED_RVA: 0x770013c
        public IBehaviourNodeCondition CreateNodeCondition()
        {
            return new T();
        }
    }
}
