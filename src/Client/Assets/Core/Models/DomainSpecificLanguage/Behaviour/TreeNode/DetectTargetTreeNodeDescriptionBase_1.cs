// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DetectTargetTreeNodeDescriptionBase`1
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DetectTargetTreeNodeDescriptionBase<T> : BehaviourTreeNodeDescription<T>, IDetectTargetTreeNodeDescription, IBehaviourTreeNodeDescription, Description.ITypedDescription, Description.IDescription, Identified.IIdentified, global::Core.Models.Typed.ITyped
        where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x82ca7c0
        public IRequirement DetectRequirement { get; }

        // PORTED_RVA: 0x82ca7c8
        public bool Inclusive { get; }

        // PORTED_RVA: 0x82ca7d0
        public string Avatars { get; }

        // PORTED_RVA: 0x82ca7d8
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x82ca7e0
        public bool TargetOnlyPlayer { get; }

        // PORTED_RVA: 0x82ca7e8
        public bool RandomTarget { get; }

        // PORTED_RVA: 0x82ca7f0
        protected DetectTargetTreeNodeDescriptionBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            DetectRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("detect_requirement"));
            Inclusive = descrNode.GetBool("inclusive", false);
            Avatars = descrNode.GetString("avatars", "");
            Tags = descrNode.GetHashSet<string>("tags");
            TargetOnlyPlayer = descrNode.GetBool("target_only_player", false);
            RandomTarget = descrNode.GetBool("random_target", false);
        }
    }
}
