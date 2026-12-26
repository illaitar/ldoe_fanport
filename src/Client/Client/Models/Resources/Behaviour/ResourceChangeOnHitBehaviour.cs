// PORTED_CLASS: Client.Models.Resources.Behaviour.ResourceChangeOnHitBehaviour
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Client.Models.Resources.Behaviour
{
    public sealed class ResourceChangeOnHitBehaviour : StatBehaviour<ResourceChangeOnHitBehaviourDescription>
    {
        private readonly CharacterModel _characterModel;

        public override bool IsSerializable
        {
            // PORTED_RVA: 0x4a2e898
            get => false;
        }

        // PORTED_RVA: 0x4a2e8a0
        public ResourceChangeOnHitBehaviour(IResource resource, ResourceChangeOnHitBehaviourDescription description, IReadOnlyArguments arguments)
            : base(resource, description)
        {
            _characterModel = (CharacterModel)resource.Entity;
            _characterModel.OnBeforeHit += OnCharacterBeforeHit;
        }

        // PORTED_RVA: 0x4a2ea70
        private void OnCharacterBeforeHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (damage <= 0 && _description.IgnoreDamageLessOrEqualThanZero)
            {
                return;
            }

            string weaponId;
            if (weaponDescription == null)
            {
                if (_description.IgnoreDamageWithoutWeapon)
                {
                    return;
                }
                weaponId = string.Empty;
            }
            else
            {
                weaponId = weaponDescription.Id;
            }

            if (_description.IgnoreWeaponIds.Contains(weaponId) != _description.IsInverted)
            {
                return;
            }

            double amount = _description.ResourceChangeAmount.Generate(_characterModel, _characterModel.Context.Arguments);
            _resource.AddAmount(amount);
            _description.ResourceChangeReward.Award(_characterModel, _characterModel.Context.Arguments);
        }

        // PORTED_RVA: 0x4a2ed1c
        protected override void OnUpdate(double deltaTime)
        {
        }

        // PORTED_RVA: 0x4a2ed20
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
