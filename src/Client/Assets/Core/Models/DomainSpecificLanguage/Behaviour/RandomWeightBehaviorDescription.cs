// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.RandomWeightBehaviorDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class RandomWeightBehaviorDescription : BehaviourTreeNodeDescription<RandomWeightBehaviorTreeNode>
    {
        // PORTED_RVA: 0x467a90c
        public List<WeightBehaviorDescription> Nodes { get; }

        // PORTED_RVA: 0x467a914
        public bool ChooseOnce { get; }

        // PORTED_RVA: 0x467a91c
        public RandomWeightBehaviorDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ChooseOnce = descrNode.GetBool("choose_once", false);
            Nodes = new List<WeightBehaviorDescription>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("nodes"))
            {
                Nodes.Add(new WeightBehaviorDescription(node));
            }
        }
    }
}
