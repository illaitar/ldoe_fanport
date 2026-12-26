// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.AttackInMovementLocationActionBase`1
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class AttackInMovementLocationActionBase<T> : RectangleWeaponAttackLocationAction<T>
        where T : AttackInMovementLocationActionDescription
    {
        protected Vector3 _startPosition;
        protected Vector3 _finishPosition;
        protected float _sqrDistance;

        public bool IsMovementInterruptedByObstacle
        {
            // PORTED_RVA: 0x7b244f8
            get;
            // PORTED_RVA: 0x7b24500
            private set;
        }

        // PORTED_RVA: 0x7b24508
        protected AttackInMovementLocationActionBase(
            T description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x7b24518
        protected override void OnInit()
        {
            base.OnInit();
            CalcMovementParameters();
        }

        // PORTED_RVA: 0x7b24558
        protected void CalcMovementParameters()
        {
            _startPosition = AttackHelper.GetCharacterPositionWithoutY(Character);
            (Vector3 finishPosition, bool isInterrupted) = Description.IsBoundsObstacle
                ? AttackHelper.CalcFinishPositionWithBounds(_location, Character, Description.Distance, _bounds)
                : AttackHelper.CalcFinishPosition(_location, Character, Description.Distance);
            _finishPosition = finishPosition;
            IsMovementInterruptedByObstacle = isInterrupted;
            _sqrDistance = (_finishPosition - _startPosition).sqrMagnitude;
        }

        // PORTED_RVA: 0x7b24628
        protected override bool GetReadyToComplete(Vector3 position)
        {
            if (!_bounds.Contains(position))
            {
                return true;
            }

            return (_finishPosition - position).sqrMagnitude < Mathf.Epsilon;
        }

        // PORTED_RVA: 0x7b246f0
        protected override Vector3 GetNextFramePosition(double deltaTime)
        {
            float step = (float)(_currentSpeed * deltaTime);
            Vector3 nextPos = Character.Position + _direction * step;
            nextPos.y = 0f;
            if ((nextPos - _startPosition).sqrMagnitude >= _sqrDistance)
            {
                return _finishPosition;
            }

            return nextPos;
        }

        // PORTED_RVA: 0x7b24798
        protected override void ProcessComplete()
        {
            if (CurrentStatus == LocationActionStatus.Complete)
            {
                return;
            }

            if (IsMovementInterruptedByObstacle)
            {
                Description.ChargeInterruptedReward.Award(Character, _location.Context.Arguments);
            }

            Complete();
        }

        // PORTED_RVA: 0x7b248b0
        protected override void UpdateSpeed(double deltaTime)
        {
            if (_currentSpeed < Description.Speed)
            {
                _currentSpeed += Description.Acceleration * (float)deltaTime;
            }
        }

        // PORTED_RVA: 0x7b248f0
        protected override float GetRadius()
        {
            return Description.Radius;
        }

        // PORTED_RVA: 0x7b24910
        protected override Vector3 GetAttackDirection()
        {
            Vector3 dir = (Target.Position - Character.Position).normalized;
            if (dir.sqrMagnitude <= Mathf.Epsilon)
            {
                dir = (Quaternion.Euler(0f, Character.Rotation.y, 0f) * Vector3.forward).normalized;
            }

            return dir;
        }

        // PORTED_RVA: 0x7b24bdc
        protected override void FollowRotation()
        {
            _isFollowTargetRotation = true;
        }
    }
}
