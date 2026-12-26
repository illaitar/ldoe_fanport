// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.CompositeBehaviourNodeConditionDescription`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public abstract class CompositeBehaviourNodeConditionDescription<T> : PoolableBehaviourNodeConditionDescription<T>, ICompositeBehaviourNodeConditionDescription, IBehaviourNodeConditionDescription, ITypedDescription, IDescription, IIdentified, ITyped where T : class, IBehaviourNodeCondition, new()
    {
        // PORTED_RVA: 0x82397f4
        public List<IBehaviourNodeConditionDescription> Conditions { get; }

        // PORTED_RVA: 0x8239308
        protected CompositeBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Conditions = new List<IBehaviourNodeConditionDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("conditions"))
            {
                Conditions.Add(FactoryManager.Factory.Build<IBehaviourNodeConditionDescription>(node.GetString("type", string.Empty), null, node));
            }
        }
    }
}
