// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DetonationWeaponLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DetonationWeaponLocationAction : WeaponAttackEffectPerkLocationAction
    {
        private readonly DetonationWeaponLocationActionDescription _detonationDescription;

        // PORTED_RVA: 0x454e228
        public DetonationWeaponLocationAction(DetonationWeaponLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _detonationDescription = description;
        }

        // PORTED_RVA: 0x454e258
        protected override void DecreaseDurability()
        {
            _weaponStack.ChangeDurability(-_weaponStack.Durability);
            WeaponSwitchedState = WeaponState.Broken;
            MakeWeaponBreak();
        }
    }
}
