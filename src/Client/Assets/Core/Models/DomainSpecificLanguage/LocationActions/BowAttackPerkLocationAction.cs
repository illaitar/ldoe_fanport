// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BowAttackPerkLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BowAttackPerkLocationAction : BowAttackLocationAction
    {
        private readonly BowWeaponAttackPerkLocationActionDescription _perkDescription;

        // PORTED_RVA: 0x4529480
        public BowAttackPerkLocationAction(
            BowWeaponAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _perkDescription = (BowWeaponAttackPerkLocationActionDescription)description;
        }

        // PORTED_RVA: 0x452956c
        public override void Update(double deltaTime)
        {
            _localElapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            LookAtTarget();

            if (_localElapsedTime > _perkDescription.MinChargeTime)
            {
                TryShoot();
                Complete();
            }
        }

        // PORTED_RVA: 0x452963c
        protected override int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            int baseDamage = base.CalculateDamage(weapon, target, critical);
            float distance = Vector3.Distance(Character.Position, target.Position);
            float totalDamage = (float)(_perkDescription.Multiplier * baseDamage + baseDamage + _perkDescription.DistanceMultiplier * (distance * baseDamage));
            return totalDamage >= 0f ? (int)totalDamage : 0;
        }

        // PORTED_RVA: 0x45297d8
        protected override void DecreaseDurability()
        {
            _weaponStack.ChangeDurability(-_perkDescription.DurabilityPrice);
            if (_weaponStack.Durability == 0 && _weaponStack.DurabilityStackDescription.Brokeable)
            {
                MakeWeaponBreak();
            }
        }
    }
}
