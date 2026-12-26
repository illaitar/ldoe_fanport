// PORTED_CLASS: Assets.Core.Models.Avatar.View.HidingObjectStandingExtensionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class HidingObjectStandingExtensionDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f40f64
        public IRequirement AliveVisibilityRequirement { get; }

        // PORTED_RVA: 0x5f40f6c
        public IRequirement DeadVisibilityRequirement { get; }

        // PORTED_RVA: 0x5f40f74
        public int InvisibilityLevel { get; }

        // PORTED_RVA: 0x5f40f7c
        public float VisibilityAnimationDuration { get; }

        // PORTED_RVA: 0x5f40f84
        public float InvisibilityAnimationDuration { get; }

        // PORTED_RVA: 0x5f40f8c
        public HidingObjectStandingExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AliveVisibilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("alive_visibility_requirement"));
            DeadVisibilityRequirement = descrNode.ContainsKey("dead_visibility_requirement")
                ? BuildTypedDescription<IRequirement>(descrNode.GetNode("dead_visibility_requirement"))
                : AliveVisibilityRequirement;
            InvisibilityLevel = descrNode.GetInt("invisibility_level", 2);
            VisibilityAnimationDuration = descrNode.GetFloat("visibility_animation_duration", 0.3f);
            InvisibilityAnimationDuration = descrNode.GetFloat("invisibility_animation_duration", 0.3f);
        }
    }
}
