// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LastHitWeaponRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LastHitWeaponRequirement : Requirement
    {
        private readonly string _weaponId;
        private readonly string _weaponTag;

        // PORTED_RVA: 0x4767d9c
        public LastHitWeaponRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _weaponId = descrNode.GetString("weapon_id", "");
            _weaponTag = descrNode.GetString("weapon_tag", "");
        }

        // PORTED_RVA: 0x4767e84
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            if (character.LastWeapon == null)
            {
                return false;
            }
            return CheckWeapon(character.LastWeapon, entity.Context.References);
        }

        // PORTED_RVA: 0x4767f90
        private bool CheckWeapon(WeaponDescription characterLastWeapon, References references)
        {
            if (!string.IsNullOrEmpty(_weaponId))
            {
                return characterLastWeapon.Id == _weaponId;
            }
            if (references.InventoryStacks.TryGetValue(characterLastWeapon.Id, out InventoryStackDescription stackDescription))
            {
                return stackDescription.Tags.Contains(_weaponTag);
            }
            return false;
        }
    }
}
