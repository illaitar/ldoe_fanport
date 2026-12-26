// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FollowTargetChargeWeaponAttackLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class FollowTargetChargeWeaponAttackLocationAction : ChargeWeaponAttackLocationAction
    {
        private FollowTargetChargeWeaponAttackLocationActionDescription _description;
        private bool _isFinishStatsCalculated;
        private Vector3 _startRotation;

        // PORTED_RVA: 0x455dd64
        public FollowTargetChargeWeaponAttackLocationAction(FollowTargetChargeWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _description = description;
        }

        // PORTED_RVA: 0x455dd94
        protected override void OnInit()
        {
            base.OnInit();
            base.LookAtTarget();
            _startRotation = Character.Rotation;
        }

        // PORTED_RVA: 0x455de34
        protected override void LookAtTarget()
        {
            Character.ClearDpadSpeed();
            if (Target == null)
            {
                return;
            }

            Vector3 direction = (GetTargetPosition() - Character.Position).normalized;
            Vector3 targetRotation = direction.RotationVector();
            float newAngle = Mathf.LerpAngle(Character.Rotation.y, targetRotation.y, Time.deltaTime * _description.FollowTargetSpeed);
            if (Mathf.Abs(_startRotation.y - newAngle) > _description.FollowTargetMaxAngle)
            {
                return;
            }

            Character.SetRotation(new Vector3(0f, newAngle, 0f));
        }

        // PORTED_RVA: 0x455e084
        protected override void OnAttackUpdate()
        {
            float followDuration = Mathf.Clamp(_description.FollowTargetDuration, 0f, _weaponDescription.AttackDamageTime - 0.1f);
            if (followDuration - _elapsedTime >= 0.0)
            {
                LookAtTarget();
                _direction = Quaternion.Euler(Character.Rotation) * Vector3.forward;
            }
            else if (!_isFinishStatsCalculated)
            {
                CalcMovementParameters();
                _isFinishStatsCalculated = true;
            }
        }
    }
}
