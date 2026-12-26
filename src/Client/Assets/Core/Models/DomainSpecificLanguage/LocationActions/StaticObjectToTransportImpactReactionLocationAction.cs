// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.StaticObjectToTransportImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class StaticObjectToTransportImpactReactionLocationAction : ImpactToTransportLocationAction
    {
        // PORTED_RVA: 0x45b08a0
        public StaticObjectToTransportImpactReactionLocationAction(ImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b08a8
        protected override Vector3 GetOwnerVelocity()
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x45b08ec
        protected override double GetOwnerImpactDamageModifier()
        {
            return 1.0;
        }
    }
}
