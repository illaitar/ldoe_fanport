// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveToUniqueAvatarTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveToUniqueAvatarTreeNodeDescription : BehaviourTreeNodeDescription<MoveToUniqueAvatarTreeNode>
    {
        // PORTED_RVA: 0x46986a4
        public string Avatar { get; }

        // PORTED_RVA: 0x46986ac
        public float Indent { get; }

        // PORTED_RVA: 0x46986b4
        public float DriveIndent { get; }

        // PORTED_RVA: 0x46986bc
        public float SpeedModifier { get; }

        // PORTED_RVA: 0x46986c4
        public bool AdjustSpeed { get; }

        // PORTED_RVA: 0x46986cc
        public MoveToUniqueAvatarTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Avatar = descrNode.GetString("avatar", string.Empty);
            Indent = descrNode.GetFloat("indent", 0.5f);
            DriveIndent = descrNode.GetFloat("drive_indent", 2f);
            SpeedModifier = descrNode.GetFloat("speed_modifier", 1f);
            AdjustSpeed = descrNode.GetBool("adjust_speed", false);
        }

        // PORTED_RVA: 0x4698484
        public float GetIndent(CharacterModel model)
        {
            if (model.States.ContainsKey("drive") && model.States["drive"].Activated)
            {
                return DriveIndent;
            }

            return Indent;
        }
    }
}
