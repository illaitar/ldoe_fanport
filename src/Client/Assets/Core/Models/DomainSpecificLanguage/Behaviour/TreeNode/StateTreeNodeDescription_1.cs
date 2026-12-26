// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StateTreeNodeDescription`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class StateTreeNodeDescription<T> : BehaviourTreeNodeDescription<T> where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7b80098
        public string State { get; }

        // PORTED_RVA: 0x7b800a0
        public HashSet<string> States { get; }

        // PORTED_RVA: 0x7b800a8
        protected StateTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            State = descrNode.GetString("state", string.Empty);
            if (descrNode.ContainsKey("states"))
            {
                States = descrNode.GetHashSetString("states");
            }
        }
    }
}
