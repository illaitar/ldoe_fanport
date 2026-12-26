// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TurretWeaponAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TurretWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float FollowAngle
        {
            // PORTED_RVA: 0x45e69e0
            get;
            // PORTED_RVA: 0x45e69e8
            private set;
        }

        // PORTED_RVA: 0x45e69f0
        public TurretWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FollowAngle = descrNode.GetFloat("follow_angle", 60f);
        }
    }
}
