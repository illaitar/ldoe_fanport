// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AIFollowTargetLocationAction
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class AIFollowTargetLocationAction : FollowAbstractLocationAction
    {
        private readonly float _speedModifier;
        private readonly bool _adjustSpeed;
        private readonly Func<AvatarMoveSpeed> _speedProvider;

        // PORTED_RVA: 0x4516d0c
        public AIFollowTargetLocationAction(
            FollowLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target,
            float speedModifier,
            bool adjustSpeed,
            Func<AvatarMoveSpeed> speedProvider = null)
            : base(description, context, owner, target)
        {
            _speedModifier = speedModifier;
            _adjustSpeed = adjustSpeed;
            _speedProvider = speedProvider;
        }

        // PORTED_RVA: 0x4516d68
        protected override float GetSpeedModifierAmount()
        {
            if (!_adjustSpeed)
            {
                return _speedModifier;
            }

            float sqrDistance = (Character.Position - DirectionOffset - TargetObject.Position).sqrMagnitude;
            if (sqrDistance < 1f)
            {
                return sqrDistance * (_speedModifier - 0.1f) + 0.1f;
            }

            return _speedModifier;
        }

        // PORTED_RVA: 0x4516e30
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
    }
}
