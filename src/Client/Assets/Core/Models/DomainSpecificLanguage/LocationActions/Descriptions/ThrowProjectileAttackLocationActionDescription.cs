// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ThrowProjectileAttackLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ThrowProjectileAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float MissShotDistance
        {
            // PORTED_RVA: 0x45e6268
            get;
        }

        public string ProjectileFlyAction
        {
            // PORTED_RVA: 0x45e6270
            get;
        }

        // PORTED_RVA: 0x45e6278
        public ThrowProjectileAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MissShotDistance = descrNode.GetFloat("miss_shot_distance", 5f);
            ProjectileFlyAction = descrNode.GetString("projectile_fly_action");
        }
    }
}
