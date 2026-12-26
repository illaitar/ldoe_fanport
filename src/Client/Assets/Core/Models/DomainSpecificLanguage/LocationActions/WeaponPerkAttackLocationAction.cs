// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.WeaponPerkAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class WeaponPerkAttackLocationAction : WeaponAttackLocationAction<WeaponPerkAttackLocationActionDescription>, IWeaponPerkAction
    {
        public double Delay
        {
            // PORTED_RVA: 0x45ceb20
            get => Description.Delay;
        }

        // PORTED_RVA: 0x45ce2c0
        public WeaponPerkAttackLocationAction(
            WeaponPerkAttackLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45ce58c
        protected override void OnStart()
        {
            base.OnStart();
            _attackDamageTime += Description.Delay;
        }

        // PORTED_RVA: 0x45ce600
        protected override int CalculateDamage(WeaponDescription weapon, CharacterModel target, bool critical)
        {
            int damage = base.CalculateDamage(weapon, target, critical);
            return (int)(damage * Description.DamageModifier + damage);
        }

        // PORTED_RVA: 0x45ce4dc
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            base.HitBehaviour(sourcePosition, weaponDescription, hitState, critical);
            ApplyAttackActionsToTarget(Target);
        }

        // PORTED_RVA: 0x45ce6b4
        protected void ApplyAttackActionsToTarget(CharacterModel target)
        {
            for (int i = 0; i < Description.IgnoreAttackActionsTags.Count; i++)
            {
                if (target.AvatarDescription.Tags.Contains(Description.IgnoreAttackActionsTags[i]))
                {
                    return;
                }
            }

            for (int i = 0; i < Description.AttackActions.Count; i++)
            {
                LocationActionDescriptionBase actionDesc = _context.References.LocationActions[Description.AttackActions[i]];
                ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDesc.Type, actionDesc, _context, Character, target);
                _location.Actions.AddAction(action);
            }
        }

        // PORTED_RVA: 0x45ce9b0
        protected override void DecreaseDurability()
        {
            _weaponStack.ChangeDurability(-Description.DurabilityPrice);
            if (_weaponStack.Durability == 0 && _weaponStack.Description.Brokeable)
            {
                WeaponSwitchedState = WeaponState.Broken;
                MakeWeaponBreak();
            }
        }

        // PORTED_RVA: 0x45cea9c
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            CallOnUpdate(deltaTime);
        }
    }
}
