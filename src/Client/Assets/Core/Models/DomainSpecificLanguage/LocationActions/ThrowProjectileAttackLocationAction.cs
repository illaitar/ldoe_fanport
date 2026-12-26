// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ThrowProjectileAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ThrowProjectileAttackLocationAction : WeaponAttackLocationAction<ThrowProjectileAttackLocationActionDescription>
    {
        private Vector3 _missPosition;

        // PORTED_RVA: 0x45b99ac
        public ThrowProjectileAttackLocationAction(ThrowProjectileAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45b9a24
        protected override void OnInit()
        {
            base.OnInit();
            _missPosition = Character.Position + Quaternion.Euler(Character.Rotation) * Vector3.forward * Description.MissShotDistance;
        }

        // PORTED_RVA: 0x45b9bac
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            LocationActionDescriptionBase actionDescription = _context.References.LocationActions.Get<LocationActionDescriptionBase>(Description.ProjectileFlyAction);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDescription.Type, actionDescription, _context, Character, Target);
            _location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x45b9dd8
        protected override bool HasTarget()
        {
            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x45b9dfc
        protected override void DecreaseDurability()
        {
            if (HasAnyTarget)
            {
                base.DecreaseDurability();
            }
        }

        // PORTED_RVA: 0x45b9e74
        protected override bool HasCritical()
        {
            if (!HasAnyTarget)
            {
                return false;
            }
            if (DamageableTarget != null)
            {
                return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments);
            }
            return _weaponDescription.CriticalCharacterRequirement.Check(Character, WeaponAttackArguments)
                && _weaponDescription.CriticalTargetRequirement.Check(Target, WeaponAttackArguments);
        }

        // PORTED_RVA: 0x45b9ef0
        public override Vector3 GetTargetPosition()
        {
            return HasAnyTarget ? base.GetTargetPosition() : _missPosition;
        }
    }
}
