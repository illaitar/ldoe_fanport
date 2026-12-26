// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.SpecificAvatarsInAvatarRelativeRectangleNodeConditionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class SpecificAvatarsInAvatarRelativeRectangleNodeConditionDescription : BehaviourNodeConditionDescription<SpecificAvatarsInAvatarRelativeRectangleNodeCondition>
    {
        // PORTED_RVA: 0x46c827c
        public HashSet<string> Avatars { get; }

        // PORTED_RVA: 0x46c8284
        public float RectForwardExtends { get; }

        // PORTED_RVA: 0x46c828c
        public float RectSideExtends { get; }

        // PORTED_RVA: 0x46c8294
        public Vector3 RectCenter { get; }

        // PORTED_RVA: 0x46c82a0
        public SpecificAvatarsInAvatarRelativeRectangleNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Avatars = descrNode.GetHashSetString("avatars");
            RectForwardExtends = descrNode.GetFloat("rect_forward_extends", 0f);
            RectSideExtends = descrNode.GetFloat("rect_side_extends", 0f);
            RectCenter = descrNode.GetVector3("rect_center");
        }
    }
}
