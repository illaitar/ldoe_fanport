// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.FollowWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class FollowWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float FollowDistance
        {
            // PORTED_RVA: 0x45dca04
            get;
            // PORTED_RVA: 0x45dca0c
            private set;
        }

        // PORTED_RVA: 0x45dca14
        public FollowWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FollowDistance = descrNode.GetFloat("follow_distance");
        }
    }
}
