// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.LootObjectToTransportImpactReactionLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class LootObjectToTransportImpactReactionLocationAction : ImpactToTransportLocationAction
    {
        private LootObjectModel _owner;

        // PORTED_RVA: 0x4570afc
        public LootObjectToTransportImpactReactionLocationAction(ImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (LootObjectModel)owner;
        }

        // PORTED_RVA: 0x4570be4
        protected override Vector3 GetOwnerVelocity()
        {
            return Vector3.zero;
        }

        // PORTED_RVA: 0x4570c28
        protected override double GetOwnerImpactDamageModifier()
        {
            return Context.References.LocationObjectDescriptions[_owner.LocationObjectId].ImpactDamageModifier;
        }
    }
}
