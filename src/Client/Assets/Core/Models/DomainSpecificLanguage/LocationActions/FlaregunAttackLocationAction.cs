// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FlaregunAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FlaregunAttackLocationAction : WeaponAttackLocationAction<FlaregunWeaponAttackLocationActionDescription>
    {
        private Vector3 _missPosition;

        // PORTED_RVA: 0x455b1cc
        public FlaregunAttackLocationAction(FlaregunWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x455b244
        protected override void OnInit()
        {
            base.OnInit();
            Vector3 forward = Quaternion.Euler(Character.Rotation) * Vector3.forward;
            _missPosition = Character.Position + forward * Description.MissDistance;
        }

        // PORTED_RVA: 0x455b3cc
        protected override void HitBehaviour(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, bool critical)
        {
            FlareLocationActionDescription flareDescription = _player.Context.References.LocationActions.Get<FlareLocationActionDescription>(Description.FlareActionId);
            FlareLocationAction action = new FlareLocationAction(flareDescription, _player, _location, Character, Target, weaponDescription, sourcePosition, hitState, critical);
            _location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x455b52c
        protected override bool HasTarget()
        {
            return _location.Actions.IsRunning;
        }

        // PORTED_RVA: 0x455b550
        protected override void DecreaseDurability()
        {
            if (HasAnyTarget)
            {
                base.DecreaseDurability();
            }
        }

        // PORTED_RVA: 0x455b5c8
        protected override bool HasCritical()
        {
            return HasAnyTarget && base.HasCritical();
        }

        // PORTED_RVA: 0x455b644
        public override Vector3 GetTargetPosition()
        {
            return HasAnyTarget ? base.GetTargetPosition() : _missPosition;
        }
    }
}
