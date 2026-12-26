// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.BehaviourNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node
{
    public class BehaviourNodeDescription : TypedDescription, IBehaviourNodeDescription, ITypedDescription, IDescription, IIdentified, ITyped, ICreateBehaviourNode
    {
        // PORTED_RVA: 0x46cd0ac
        public bool CheckBefore { get; }

        // PORTED_RVA: 0x46cd0b4
        public IEnumerable<KeyValuePair<string, IBehaviourNodeConditionDescription>> Transitions { get; }

        // PORTED_RVA: 0x46cd0bc
        public IBehaviourTreeNodeDescription BehaviourTree { get; }

        // PORTED_RVA: 0x46cd0c4
        public BehaviourNodeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CheckBefore = descrNode.GetBool("check_before", false);
            Transitions = BuildTypedDictionaryDescription<IBehaviourNodeConditionDescription>(descrNode.GetNode("transitions"));
            BehaviourTree = BuildTypedDescription<IBehaviourTreeNodeDescription>(descrNode.GetNode("behaviour_tree"));
        }

        // PORTED_RVA: 0x46cd1f0
        public IBehaviourNode GetNode()
        {
            BehaviourNode node = NodePool.GetNode<BehaviourNode>(this);
            node.SetDescription(this);
            return node;
        }

        // PORTED_RVA: 0x46cd27c
        public void ReleaseNode(IBehaviourNode node)
        {
            NodePool.ReleaseNode(node);
        }

        // PORTED_RVA: 0x46cd388
        IBehaviourNode ICreateBehaviourNode.CreateNode()
        {
            return new BehaviourNode();
        }
    }
}
