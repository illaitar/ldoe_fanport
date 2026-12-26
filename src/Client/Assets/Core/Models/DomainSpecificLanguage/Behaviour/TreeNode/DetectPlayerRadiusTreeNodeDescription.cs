// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectPlayerRadiusTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DetectPlayerRadiusTreeNodeDescription : BehaviourTreeNodeDescription<DetectPlayerRadiusTreeNode>
    {
        // PORTED_RVA: 0x4684e64
        public float SqrRadius { get; private set; }

        // PORTED_RVA: 0x4684e74
        public IRequirement DetectRequirement { get; private set; }

        // PORTED_RVA: 0x4684e84
        public DetectPlayerRadiusTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SqrRadius = descrNode.GetFloat("sqr_radius", 0f);
            IDictionary<string, object> reqNode = descrNode.GetNode("detect_requirement");
            DetectRequirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", ""), reqNode);
        }
    }
}
