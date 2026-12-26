// PORTED_CLASS: Assets.Core.Models.Weapon.WeaponRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Weapon
{
    public class WeaponRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _weapon;

        // PORTED_RVA: 0x5b7a4e8
        public WeaponRequirement(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _weapon = descrNode.GetString("weapon");
        }

        // PORTED_RVA: 0x5b7a59c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((CharacterModel)entity).CurrentDefaultWeaponDescription.Id == _weapon;
        }
    }
}
