// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GrenadeLauncherAttackPerkLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GrenadeLauncherAttackPerkLocationAction : GrenadeLauncherWeaponAttackLocationAction, IWeaponPerkAction
    {
        private readonly GrenadeLauncherAttackPerkLocationActionDescription _description;

        public double Delay
        {
            // PORTED_RVA: 0x4562660
            get => 0.0;
        }

        // PORTED_RVA: 0x4562098
        public GrenadeLauncherAttackPerkLocationAction(GrenadeLauncherAttackPerkLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
            WeaponAttackArguments.Set("danger_level", _description.DangerLevel);
        }

        // PORTED_RVA: 0x4562190
        protected override void OnInit()
        {
            base.OnInit();
            _attackDamageTime += _description.Delay;
        }

        // PORTED_RVA: 0x45624e4
        protected override float GetWeaponDamage(WeaponDescription weapon)
        {
            return _description.Damage;
        }

        // PORTED_RVA: 0x45624fc
        protected override void DecreaseDurability()
        {
            _weaponStack.ChangeDurability(-_description.DurabilityPrice);
            if (_weaponStack.Durability == 0 && _weaponStack.DurabilityStackDescription.Brokeable)
            {
                MakeWeaponBreak();
            }
        }

        // PORTED_RVA: 0x45625dc
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }
    }
}
