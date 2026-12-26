// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FollowTargetChargeWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FollowTargetChargeWeaponAttackLocationActionDescription : AttackInMovementLocationActionDescription
    {
        public float FollowTargetDuration
        {
            // PORTED_RVA: 0x45dc914
            get;
        }

        public float FollowTargetSpeed
        {
            // PORTED_RVA: 0x45dc91c
            get;
        }

        public float FollowTargetMaxAngle
        {
            // PORTED_RVA: 0x45dc924
            get;
        }

        // PORTED_RVA: 0x45dc92c
        public FollowTargetChargeWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FollowTargetDuration = descrNode.GetFloat("follow_target_duration");
            FollowTargetSpeed = descrNode.GetFloat("follow_target_speed");
            FollowTargetMaxAngle = descrNode.GetFloat("follow_target_max_angle");
        }
    }
}
