// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetVarRandomTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetVarRandomTreeNodeDescription : BehaviourTreeNodeDescription<SetVarRandomTreeNode>
    {
        // PORTED_RVA: 0x46a01fc
        public string Key { get; }

        // PORTED_RVA: 0x46a0204
        public List<double> Range { get; }

        // PORTED_RVA: 0x46a020c
        public SetVarRandomTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Range = descrNode.GetDoubleList("range");
        }
    }
}
