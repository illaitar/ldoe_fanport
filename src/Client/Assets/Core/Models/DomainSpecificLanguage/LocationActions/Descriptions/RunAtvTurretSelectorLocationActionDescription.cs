// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RunAtvTurretSelectorLocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    internal class RunAtvTurretSelectorLocationActionDescription : LocationActionDescriptionBase
    {
        public string StackId
        {
            // PORTED_RVA: 0x45e2aa8
            get;
        }

        public float Radius
        {
            // PORTED_RVA: 0x45e2ab0
            get;
        }

        public string WeaponId
        {
            // PORTED_RVA: 0x45e2ab8
            get;
        }

        public HashSet<string> AvatarFilter
        {
            // PORTED_RVA: 0x45e2ac0
            get;
        }

        public IRequirement AttackRequirement
        {
            // PORTED_RVA: 0x45e2ac8
            get;
            // PORTED_RVA: 0x45e2ad0
            private set;
        }

        // PORTED_RVA: 0x45e2ad8
        public RunAtvTurretSelectorLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id");
            Radius = descrNode.GetFloat("radius");
            WeaponId = descrNode.GetString("weapon");
            AvatarFilter = descrNode.GetHashSetString("filter_avatar");
            AttackRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("attack_requirement"));
        }
    }
}
