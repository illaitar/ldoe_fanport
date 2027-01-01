// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AIMovePathLocationAction
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AIMovePathLocationAction : MovePathLocationAction
    {
        private readonly float _speedModifier;
        private readonly bool _adjustSpeed;
        private readonly bool _strictConfirm;
        private readonly Func<AvatarMoveSpeed> _speedProvider;

        // PORTED_RVA: 0x4516ef8
        public AIMovePathLocationAction(
            MovePathLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target,
            float speedModifier,
            bool adjustSpeed,
            bool strictConfirm,
            Func<AvatarMoveSpeed> speedProvider = null)
            : base(description, context, owner, target)
        {
            _speedModifier = speedModifier;
            _adjustSpeed = adjustSpeed;
            _strictConfirm = strictConfirm;
            _speedProvider = speedProvider;
        }

        // PORTED_RVA: 0x4516f50
        protected override float GetSpeedModifier()
        {
            if (!_adjustSpeed || Waypoints == null || Waypoints.Length == 0)
            {
                return _speedModifier;
            }

            float sqrDistance = (Character.Position - Waypoints[Waypoints.Length - 1]).sqrMagnitude;
            if (sqrDistance < 1f)
            {
                return sqrDistance * (_speedModifier - 0.1f) + 0.1f;
            }

            return _speedModifier;
        }

        // PORTED_RVA: 0x4517014
        protected override float UpdateMovementSpeed(float dpadSpeed)
        {
            if (_speedProvider != null)
            {
                return _speedProvider().ApplyTo(Character, dpadSpeed);
            }

            Character.SetDpadSpeed(dpadSpeed);
            // LDOE_PATCH: Apply non-persistent runtime hit-stagger slow multiplier
            return Character.CurrentDpadSpeed * Character.AvatarDescription.MoveSpeed * (float)Character.SpeedModifier.GetAmount() * Character.RuntimeHitSlowMultiplier;
        }

        // PORTED_RVA: 0x4517078
        protected override bool GetStrictConfirm()
        {
            return _strictConfirm;
        }
    }
}
