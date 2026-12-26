// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BehaviourNodeConditionDescription`1
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class BehaviourNodeConditionDescription<T> : TypedDescription, IBehaviourNodeConditionDescription, ITypedDescription, IDescription, IIdentified, ITyped where T : class, IBehaviourNodeCondition, new()
    {
        private readonly T _node;

        // PORTED_RVA: 0x7fa0314
        protected BehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _node = new T();
            _node.SetDescription(this);
        }

        // PORTED_RVA: 0x7fa0408
        public IBehaviourNodeCondition GetNodeCondition()
        {
            return _node;
        }

        // PORTED_RVA: 0x7fa0410
        public void ReleaseNodeCondition(IBehaviourNodeCondition node)
        {
        }
    }
}
