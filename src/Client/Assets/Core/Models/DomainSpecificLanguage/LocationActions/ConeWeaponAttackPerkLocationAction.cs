// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ConeWeaponAttackPerkLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ConeWeaponAttackPerkLocationAction : ConeWeaponAttackLocationAction
    {
        private readonly ConeWeaponAttackPerkLocationActionDescription _perkDescription;

        // PORTED_RVA: 0x4542778
        public ConeWeaponAttackPerkLocationAction(ConeWeaponAttackPerkLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _perkDescription = description;
        }

        // PORTED_RVA: 0x45427a4
        protected override void OnStart()
        {
            base.OnStart();
            _attackDamageTime += _perkDescription.Delay;
        }

        // PORTED_RVA: 0x454280c
        protected override int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            int damage = base.CalculateDamage(weapon, target, critical);
            return (int)(_perkDescription.DamageModifier * damage + damage);
        }

        // PORTED_RVA: 0x45428b4
        protected override void DecreaseDurability()
        {
            _weaponStack.ChangeDurability(-_perkDescription.DurabilityPrice);
            if (_weaponStack.Durability == 0 && _weaponStack.Description.Brokeable)
            {
                WeaponSwitchedState = WeaponState.Broken;
                Character.States.Deactivate("busy");
                MakeWeaponBreak();
            }
        }
    }
}
