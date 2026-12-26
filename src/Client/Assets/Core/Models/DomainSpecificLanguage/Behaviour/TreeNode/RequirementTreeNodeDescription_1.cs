// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RequirementTreeNodeDescription`1
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class RequirementTreeNodeDescription<T> : WrappedBehaviourTreeNodeDescription<T> where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7a6a53c
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x7a6a544
        public RequirementTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("requirement");
            string type = node.GetString("type", string.Empty);
            Requirement = FactoryManager.Factory.Build<IRequirement>(type, new object[] { node });
        }
    }
}
