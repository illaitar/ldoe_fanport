// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.ExternalBehaviourNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Assets.Core.Models.Identified;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node
{
    public class ExternalBehaviourNodeDescription : TypedDescription, IBehaviourNodeDescription, ITypedDescription, IDescription, IIdentified, ITyped, ICreateBehaviourNode
    {
        private readonly string _id;

        // PORTED_RVA: 0x46cd3d8
        public string ExternalBehaviorNodeId => _id;

        // PORTED_RVA: 0x46cd480
        public bool CheckBefore => false;

        // PORTED_RVA: 0x46cd488
        public IEnumerable<KeyValuePair<string, IBehaviourNodeConditionDescription>> Transitions => null;

        // PORTED_RVA: 0x46cd490
        public IBehaviourTreeNodeDescription BehaviourTree => null;

        // PORTED_RVA: 0x46cd3e0
        public ExternalBehaviourNodeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _id = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x46cd498
        public IBehaviourNode GetNode()
        {
            return References.Instance.ExternalBehaviourNodes[_id].GetNode();
        }

        // PORTED_RVA: 0x46cd5f4
        public void ReleaseNode(IBehaviourNode node)
        {
            References.Instance.ExternalBehaviourNodes[_id].ReleaseNode(node);
        }

        // PORTED_RVA: 0x46cd758
        IBehaviourNode ICreateBehaviourNode.CreateNode()
        {
            return new BehaviourNode();
        }
    }
}
