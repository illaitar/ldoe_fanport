// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DogWeaponAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DogWeaponAttackLocationAction : WeaponAttackLocationAction<SimpleWeaponAttackLocationActionDescription>
    {
        // PORTED_RVA: 0x454f524
        public DogWeaponAttackLocationAction(SimpleWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x454f59c
        protected override float GetWeaponDamage(WeaponDescription weapon)
        {
            return Character.Context.References.WeaponStatAmounts["damage"].Generate(Character, weapon, _weaponStack, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x454f5f8
        protected override void HitAttackSelfReward(WeaponDescription weaponDescription, int damage, Arguments.Arguments arguments)
        {
            base.HitAttackSelfReward(weaponDescription, damage, arguments);
            _context.AnalyticsManager.LocationsAnalyticsAggregatorController.TrackAllyDamageDeal(damage);
            Character.ChangeArmorDurability(-1, false);
        }
    }
}
