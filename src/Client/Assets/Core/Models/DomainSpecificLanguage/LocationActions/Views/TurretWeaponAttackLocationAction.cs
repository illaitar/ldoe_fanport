// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TurretWeaponAttackLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TurretWeaponAttackLocationAction : WeaponAttackLocationAction<TurretWeaponAttackLocationActionDescription>
    {
        private float _baseAngle;

        // PORTED_RVA: 0x465a08c
        public TurretWeaponAttackLocationAction(TurretWeaponAttackLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _baseAngle = (float)Character.Stats["base_angle"].GetAmount();
        }

        // PORTED_RVA: 0x465a230
        protected override bool HasTarget()
        {
            if (!base.HasTarget())
            {
                return false;
            }

            float attackRange = GetAttackRange();
            if (!CheckDistance(GetTargetPosition(), Character.Position, attackRange * attackRange))
            {
                return false;
            }

            return CheckAngle(GetTargetPosition());
        }

        // PORTED_RVA: 0x465a5a4
        protected override void LookAtTarget()
        {
            Character.ClearDpadSpeed();
            if (_isFollowTargetRotation && HasAnyTarget && CheckAngle(GetTargetPosition()))
            {
                Vector3 direction = (GetTargetPosition() - Character.Position).normalized;
                Character.SetRotation(direction.RotationVector(), true);
            }
        }

        // PORTED_RVA: 0x465a358
        protected bool CheckDistance(Vector3 characterPosition, Vector3 sourcePosition, float sqrRadius)
        {
            return (characterPosition - sourcePosition).sqrMagnitude <= sqrRadius;
        }

        // PORTED_RVA: 0x465a384
        private bool CheckAngle(Vector3 targetPosition)
        {
            Vector3 baseDirection = Quaternion.Euler(0f, _baseAngle, 0f) * Vector3.forward;
            float angle = Vector3.Angle(baseDirection, targetPosition - Character.Position);
            return Mathf.Abs(angle) <= Description.FollowAngle;
        }
    }
}
