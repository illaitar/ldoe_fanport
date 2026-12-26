// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container.BehaviourTreeNodeDescriptionContainer
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.Container
{
    public class BehaviourTreeNodeDescriptionContainer : Description.Description, IBehaviourTreeNodeDescriptionContainer, Description.IDescription, Identified.IIdentified
    {
        // PORTED_RVA: 0x46a6458
        public IBehaviourTreeNodeDescription BehaviourTreeNodeDescription { get; private set; }

        // PORTED_RVA: 0x46a63dc
        public BehaviourTreeNodeDescriptionContainer(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BehaviourTreeNodeDescription = BuildTypedDescription<IBehaviourTreeNodeDescription>(descrNode);
        }
    }
}
