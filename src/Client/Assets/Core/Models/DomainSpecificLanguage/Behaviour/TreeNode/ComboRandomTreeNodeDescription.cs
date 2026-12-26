// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ComboRandomTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ComboRandomTreeNodeDescription : BehaviourTreeNodeDescription<ComboRandomTreeNode>
    {
        // PORTED_RVA: 0x4682200
        public List<string> Strikes { get; }

        // PORTED_RVA: 0x4682208
        public List<float> Probabilities { get; }

        // PORTED_RVA: 0x4682210
        public ComboRandomTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Strikes = descrNode.GetStringList("strikes");
            Probabilities = descrNode.GetFloatList("probabilities");
        }
    }
}
