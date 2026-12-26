// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ChargeThrowItemsLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ChargeThrowItemsLocationAction : RectangleWeaponAttackLocationAction<ChargeThrowItemsLocationActionDescription>
    {
        private readonly List<ChargeThrowItem> _throwItems = new List<ChargeThrowItem>();
        private readonly HashSet<ChargeThrowItem> _activeThrowItems = new HashSet<ChargeThrowItem>();
        private readonly Dictionary<ThrowableItem, ChargeThrowItem> _throwItemsByModel = new Dictionary<ThrowableItem, ChargeThrowItem>();
        private Vector3 _startPosition;
        private Vector3 _finishPosition;
        private Vector3 _targetPosition;
        private float _sqrChargeDistance;
        private double _chargeFinishTime;
        private bool _chargeStarted;
        private bool _chargeFinished;

        // PORTED_RVA: 0x453a964
        // PORTED_RVA: 0x453aa00
        public event Action OnChargeStarted;

        // PORTED_RVA: 0x453aa9c
        // PORTED_RVA: 0x453ab38
        public event Action OnStaggerStarted;

        // PORTED_RVA: 0x453abd4
        // PORTED_RVA: 0x453ac84
        public event Action<ChargeThrowItem> ThrowItemReleased;

        // PORTED_RVA: 0x453ad34
        // PORTED_RVA: 0x453ade4
        public event Action<ChargeThrowItem> ThrowItemCancelled;

        // PORTED_RVA: 0x453ae94
        // PORTED_RVA: 0x453af44
        public event Action<ChargeThrowItem> ItemGrounded;

        // PORTED_RVA: 0x453aff4
        public CharacterModel CharacterModel => Character;

        // PORTED_RVA: 0x453b030
        public IReadOnlyList<ChargeThrowItem> ThrowItems => _throwItems;

        public bool IsMovementInterruptedByObstacle
        {
            // PORTED_RVA: 0x453b038
            get;
            // PORTED_RVA: 0x453b040
            private set;
        }

        // PORTED_RVA: 0x453b048
        public ChargeThrowItemsLocationAction(
            ChargeThrowItemsLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x453b1b4
        protected override void OnInit()
        {
            _targetPosition = Description.TargetPoint.Generate(
                _context.LocationModel.Context.Player,
                _context.LocationModel,
                Character,
                _context.LocationModel.Context.Arguments);
            base.OnInit();
            CalcMovementParameters();
            GenerateThrowItems();
            AttachThrowItems();
        }

        // PORTED_RVA: 0x453bc6c
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_chargeFinished)
            {
                if (_elapsedTime >= _attackDamageTime)
                {
                    StartCharge();
                    Character.SetDpadSpeed((float)_currentSpeed);
                    UpdatePositionAndComplete(deltaTime);
                    TryReleaseThrowItems();
                    ProcessHit();
                    if (_isReadyToComplete)
                    {
                        FinishCharge();
                    }
                }

                CallOnUpdate(deltaTime);
            }
            else
            {
                CallOnUpdate(deltaTime);
                TryCompleteFinishedCharge();
            }
        }

        // PORTED_RVA: 0x453c250
        public Vector3 GetThrowStartPosition(ChargeThrowItem throwItem)
        {
            return Character.Position + Vector3.up * Description.AdditionalHeight;
        }

        // PORTED_RVA: 0x453ba90
        private void AttachThrowItems()
        {
            foreach (ChargeThrowItem item in _throwItems)
            {
                item.Item.OnItemGrounded += OnItemGrounded;
                _throwItemsByModel[item.Item] = item;
            }
        }

        // PORTED_RVA: 0x453c328
        private void DetachThrowItems()
        {
            foreach (ChargeThrowItem item in _throwItems)
            {
                item.Item.OnItemGrounded -= OnItemGrounded;
            }

            _throwItemsByModel.Clear();
        }

        // PORTED_RVA: 0x453b324
        private void CalcMovementParameters()
        {
            _startPosition = AttackHelper.GetCharacterPositionWithoutY(Character);
            (Vector3 finishPosition, bool isInterrupted) = Description.IsBoundsObstacle
                ? AttackHelper.CalcFinishPositionWithBounds(_context.LocationModel, Character, (_targetPosition - _startPosition).magnitude, _bounds)
                : AttackHelper.CalcFinishPosition(_context.LocationModel, Character, (_targetPosition - _startPosition).magnitude);
            IsMovementInterruptedByObstacle = isInterrupted;
            _finishPosition = finishPosition;
            _sqrChargeDistance = (_finishPosition - _startPosition).sqrMagnitude;
        }

        // PORTED_RVA: 0x453b4b0
        private void GenerateThrowItems()
        {
            if (Description.ThrowItemsCount == 0)
            {
                return;
            }

            LocationObjectDescription objectDescription = _context.References.LocationObjectDescriptions[Description.LocationObjectForThrowId];
            Vector3 right = Quaternion.AngleAxis(90f, Vector3.up) * _direction.normalized;

            for (int i = 0; i < Description.ThrowItemsCount; i++)
            {
                float distance = Description.ThrowStartDistance + Description.ThrowDistanceStep * i + UnityEngine.Random.Range(Description.ThrowForwardRandomRange.x, Description.ThrowForwardRandomRange.y);
                if (distance * distance > _sqrChargeDistance)
                {
                    return;
                }

                float sideDir = GetSideDirection(i);
                float sideOffset = UnityEngine.Random.Range(Description.ThrowSideDistanceRange.x, Description.ThrowSideDistanceRange.y);
                Vector3 dirNorm = _direction.normalized;
                Vector3 targetPos = _startPosition + dirNorm * distance + right * (sideDir * sideOffset);
                targetPos.y = 0f;

                float clampedDistance = distance <= 0f ? 0f : distance;
                float releaseTime = _attackDamageTime + CalcMovementTimeToDistance(clampedDistance);
                Vector3 startPos = _startPosition + dirNorm * clampedDistance + Vector3.up * Description.AdditionalHeight;
                float flightTime = AttackHelper.CalculateFlightTime(startPos, targetPos) / Description.SpeedCoeff;
                ThrowableItem throwable = new ThrowableItem(Description.LocationObjectForThrowId, _context.LocationModel.Context, Character, objectDescription);
                _throwItems.Add(new ChargeThrowItem(throwable, targetPos, releaseTime, flightTime, Description.PoolItemId));
            }

            float GetSideDirection(int index)
            {
                float sign = (index % 2 != 0) ? 1f : -1f;
                return Description.StartLeft ? sign : -sign;
            }

            float CalcMovementTimeToDistance(float distance)
            {
                if (distance <= 0f)
                {
                    return 0f;
                }

                float acceleration = Description.Acceleration;
                if (acceleration <= 0f)
                {
                    return 0f;
                }

                float speed = Description.Speed;
                if (speed <= 0f)
                {
                    return 0f;
                }

                float accelTime = speed / acceleration;
                float accelDistance = accelTime * acceleration * 0.5f * accelTime;
                if (distance <= accelDistance)
                {
                    return Mathf.Sqrt((distance + distance) / acceleration);
                }

                return accelTime + (distance - accelDistance) / speed;
            }
        }

        // PORTED_RVA: 0x453be68
        private void StartCharge()
        {
            if (!_chargeStarted)
            {
                _chargeStarted = true;
                OnChargeStarted?.Invoke();
            }
        }

        // PORTED_RVA: 0x453be94
        private void TryReleaseThrowItems()
        {
            foreach (ChargeThrowItem item in _throwItems)
            {
                if (!item.IsReleased && !item.IsCancelled && item.ReleaseTime <= _elapsedTime)
                {
                    item.MarkReleased();
                    _activeThrowItems.Add(item);
                    ThrowItemReleased?.Invoke(item);
                }
            }
        }

        // PORTED_RVA: 0x453c048
        private new void ProcessHit()
        {
            HitBehaviour(Character.Position, _weaponDescription, HitState, false);
            CallHit(false, false);
        }

        // PORTED_RVA: 0x453c0ec
        private void FinishCharge()
        {
            if (_chargeFinished)
            {
                return;
            }

            _chargeFinished = true;
            _chargeFinishTime = _elapsedTime;
            Character.ClearDpadSpeed();
            if (!IsMovementInterruptedByObstacle)
            {
                CancelPendingThrowItems();
            }
            else
            {
                Description.ChargeInterruptedReward.Award(Character, Character.Context.Arguments);
                CancelPendingThrowItems();
                OnStaggerStarted?.Invoke();
            }

            TryCompleteFinishedCharge();
        }

        // PORTED_RVA: 0x453c5fc
        private void CancelPendingThrowItems()
        {
            foreach (ChargeThrowItem item in _throwItems)
            {
                if (!item.IsReleased && !item.IsCancelled && !item.IsGrounded)
                {
                    item.MarkCancelled();
                    item.Item.OnItemGrounded -= OnItemGrounded;
                    ThrowItemCancelled?.Invoke(item);
                }
            }
        }

        // PORTED_RVA: 0x453c7f0
        private void OnItemGrounded(ThrowableItem item)
        {
            if (!_throwItemsByModel.TryGetValue(item, out ChargeThrowItem throwItem))
            {
                return;
            }

            _activeThrowItems.Remove(throwItem);
            throwItem.MarkGrounded();
            item.OnItemGrounded -= OnItemGrounded;
            item.CallUse(Owner);
            ItemGrounded?.Invoke(throwItem);
            TryCompleteFinishedCharge();
        }

        // PORTED_RVA: 0x453bda0
        private void TryCompleteFinishedCharge()
        {
            if (_chargeFinished && _activeThrowItems.Count <= 0)
            {
                float waitTime = IsMovementInterruptedByObstacle ? Description.StaggerTime : Description.TimeToThrowComplete;
                if (_elapsedTime - _chargeFinishTime >= waitTime)
                {
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x453c930
        protected override bool CheckEnemyTargetToAttack(CharacterModel targetCharacter)
        {
            if (!Description.Avatars.Contains(targetCharacter.AvatarDescription.Id))
            {
                return false;
            }

            if (_damagedCharacters.Contains(targetCharacter))
            {
                return false;
            }

            if (!CheckEnemy(targetCharacter))
            {
                return false;
            }

            if (!CheckTargetAhead(targetCharacter.Position, Character.Position))
            {
                return false;
            }

            return CheckIntersection(targetCharacter, Character.Position);
        }

        // PORTED_RVA: 0x453cab4
        private bool CheckTargetAhead(Vector3 targetPosition, Vector3 sourcePosition)
        {
            return Vector3.Angle((targetPosition - sourcePosition).normalized, _direction) <= 90f;
        }

        // PORTED_RVA: 0x453cca4
        private bool CheckIntersection(CharacterModel target, Vector3 sourcePosition)
        {
            Bounds bounds = target.Bounds;
            float sizeX = bounds.extents.x * 2f;
            float sizeZ = bounds.extents.z * 2f;
            float radius = Mathf.Min(sizeX, sizeZ) * 0.5f;
            Vector3 start = new Vector3(bounds.center.x - sizeX * 0.5f + radius, 0f, bounds.center.z - sizeZ * 0.5f + radius);
            if (CheckCirclesIntersection(start, radius, sourcePosition))
            {
                return true;
            }

            Vector3 end = new Vector3(bounds.center.x + sizeX * 0.5f - radius, 0f, bounds.center.z + sizeZ * 0.5f - radius);
            if (start != end && CheckCirclesIntersection(end, radius, sourcePosition))
            {
                return true;
            }

            int steps = (int)((Mathf.Max(sizeX, sizeZ) - radius) / radius);
            for (int i = 2; i <= steps; i++)
            {
                if (CheckCirclesIntersection(start + Vector3.right * radius * (i - 1), radius, sourcePosition))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x453cf04
        private bool CheckCirclesIntersection(Vector3 targetPosition, float targetRadius, Vector3 sourcePosition)
        {
            float radius = Description.Radius;
            if ((targetPosition - sourcePosition).sqrMagnitude > (radius + targetRadius) * (radius + targetRadius))
            {
                return false;
            }

            float radius2 = radius + radius;
            Vector3 backPos = sourcePosition + _direction * radius2 * -0.75f;
            return (targetPosition - backPos).sqrMagnitude <= (radius2 + targetRadius) * (radius2 + targetRadius);
        }

        // PORTED_RVA: 0x453d014
        protected override bool GetReadyToComplete(Vector3 position)
        {
            if (!_bounds.Contains(position))
            {
                return true;
            }

            return (_finishPosition - position).sqrMagnitude < Mathf.Epsilon;
        }

        // PORTED_RVA: 0x453d0dc
        protected override Vector3 GetNextFramePosition(double deltaTime)
        {
            Vector3 pos = Character.Position;
            float step = (float)(_currentSpeed * deltaTime);
            Vector3 nextPos = new Vector3(pos.x + _direction.x * step, 0f, pos.z + _direction.z * step);
            if ((nextPos - _startPosition).sqrMagnitude >= _sqrChargeDistance)
            {
                return _finishPosition;
            }

            return nextPos;
        }

        // PORTED_RVA: 0x453d1a4
        protected override void ProcessComplete()
        {
            FinishCharge();
        }

        // PORTED_RVA: 0x453d1a8
        protected override void UpdateSpeed(double deltaTime)
        {
            if (_currentSpeed < Description.Speed)
            {
                _currentSpeed += Description.Acceleration * deltaTime;
            }
        }

        // PORTED_RVA: 0x453d220
        protected override float GetRadius()
        {
            return Description.Radius;
        }

        // PORTED_RVA: 0x453d268
        protected override Vector3 GetAttackDirection()
        {
            Vector3 dir = (_targetPosition - Character.Position).normalized;
            if (dir.sqrMagnitude <= Mathf.Epsilon)
            {
                dir = (Quaternion.Euler(Character.Rotation) * Vector3.forward).normalized;
            }

            return dir;
        }

        // PORTED_RVA: 0x453d53c
        public override Vector3 GetTargetPosition()
        {
            return _targetPosition;
        }

        // PORTED_RVA: 0x453d54c
        protected override void LookAtTarget()
        {
            Character.ClearDpadSpeed();
            if (_isFollowTargetRotation && Weapon.LookAtTarget)
            {
                Character.SetRotation(GetAttackDirection().RotationVector());
            }
        }

        // PORTED_RVA: 0x453d5ec
        protected override void FollowRotation()
        {
            _isFollowTargetRotation = true;
        }

        // PORTED_RVA: 0x453d5f8
        protected override void Completed()
        {
            DetachThrowItems();
            base.Completed();
        }

        // PORTED_RVA: 0x453d648
        protected override void Disposed()
        {
            DetachThrowItems();
            base.Disposed();
        }
    }
}
