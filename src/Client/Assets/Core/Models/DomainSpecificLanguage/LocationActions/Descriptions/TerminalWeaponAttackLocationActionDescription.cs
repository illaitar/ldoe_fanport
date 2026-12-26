// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TerminalWeaponAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public sealed class TerminalWeaponAttackLocationActionDescription : RectangleWeaponAttackLocationActionDescription
    {
        public float FollowTimeDuration
        {
            // PORTED_RVA: 0x45e5c80
            get;
        }

        public Vector3 DefaultAttackDirection
        {
            // PORTED_RVA: 0x45e5c88
            get;
        }

        // PORTED_RVA: 0x45e5c94
        public TerminalWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FollowTimeDuration = descrNode.GetFloat("follow_time_duration");
            DefaultAttackDirection = descrNode.GetVector3("default_attack_direction");
        }
    }
}
