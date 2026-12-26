// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveToPointOfInterestTreeNodeDescriptionBase`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveToPointOfInterestTreeNodeDescriptionBase<T> : BehaviourTreeNodeDescription<T>, IMoveToPointOfInterestTreeNodeDescription, IBehaviourTreeNodeDescription, Description.ITypedDescription, Description.IDescription, Identified.IIdentified, global::Core.Models.Typed.ITyped where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7473c40
        public string Key { get; }

        // PORTED_RVA: 0x7473c48
        public float Indent { get; }

        // PORTED_RVA: 0x7473c50
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x7473c58
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x7473c60
        public bool StrictMoveConfirm { get; }

        // PORTED_RVA: 0x7473c68
        public bool AlwaysCheckPath { get; }

        // PORTED_RVA: 0x7473c70
        public bool FinishIfThereIsNoPath { get; }

        // PORTED_RVA: 0x7473c78
        public MoveToPointOfInterestTreeNodeDescriptionBase(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Indent = descrNode.GetFloat("indent", 0.5f);
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", false);
            StrictMoveConfirm = descrNode.GetBool("strict_move_confirm", false);
            AlwaysCheckPath = descrNode.GetBool("always_check_path", false);
            FinishIfThereIsNoPath = descrNode.GetBool("finish_if_there_is_no_path", false);
        }
    }
}
