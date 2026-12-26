// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.CharacterToTransportImpactReactionLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class CharacterToTransportImpactReactionLocationAction : ImpactToTransportLocationAction
    {
        private readonly CharacterModel _owner;
        private readonly IResourceCollection _ownerResources;

        // PORTED_RVA: 0x4538868
        public CharacterToTransportImpactReactionLocationAction(
            ImpactReactionActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _ownerResources = _owner.Get<IResourceCollection>("stats");
        }

        // PORTED_RVA: 0x4538974
        protected override Vector3 GetOwnerVelocity()
        {
            return _owner.GetProperty<Vector3Property>("speed").Value;
        }

        // PORTED_RVA: 0x45389ec
        protected override double GetOwnerImpactDamageModifier()
        {
            return _ownerResources["impact_attack_modifier"].GetAmount();
        }
    }
}
