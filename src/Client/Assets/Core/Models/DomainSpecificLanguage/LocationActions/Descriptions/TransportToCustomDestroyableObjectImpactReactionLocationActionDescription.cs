// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.TransportToCustomDestroyableObjectImpactReactionLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class TransportToCustomDestroyableObjectImpactReactionLocationActionDescription : LocationActionDescriptionBase
    {
        public float MinDamageSpeed
        {
            // PORTED_RVA: 0x45e68e8
            get;
        }

        public float AngularVelocityDamageDivider
        {
            // PORTED_RVA: 0x45e68f0
            get;
        }

        public float DestroyVelocityMultiplier
        {
            // PORTED_RVA: 0x45e68f8
            get;
        }

        // PORTED_RVA: 0x45e6900
        public TransportToCustomDestroyableObjectImpactReactionLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MinDamageSpeed = descrNode.GetFloat("min_damage_speed");
            AngularVelocityDamageDivider = descrNode.GetFloat("angular_velocity_damage_divider", 100f);
            DestroyVelocityMultiplier = descrNode.GetFloat("destroy_velocity_multiplier");
        }
    }
}
