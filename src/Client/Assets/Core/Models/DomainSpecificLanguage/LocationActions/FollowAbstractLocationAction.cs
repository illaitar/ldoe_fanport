// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.FollowAbstractLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class FollowAbstractLocationAction : LocationActionBase<FollowLocationActionDescription>, ICharacterLocationAction, ILocationAction, ISerializableObject
    {
        private const float PathFindingRate = 0.1f;
        protected Vector3 DirectionOffset;
        private readonly bool _isPlayer;
        private readonly LocationModel _location;
        private readonly IState _cancelled;
        private readonly IResource _smoothStartMovementTimeStat;
        private double _elapsedTime;
        private Vector3[] _path;
        private int _nextWaypointIndex;
        private bool _followed;
        private int _directionOffsetAngle;
        private bool _smoothMovementStarted;
        private double _elapsedTimeFromStart;
        protected BattleContext _context;
        private float _weaponRangeOrigin;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x455be74
            get;
        }

        public LocationObjectModel TargetObject
        {
            // PORTED_RVA: 0x455be7c
            get;
        }

        public bool Followed
        {
            // PORTED_RVA: 0x455be84
            get => _followed;
        }

        protected virtual bool CheckStuckOffNavMesh
        {
            // PORTED_RVA: 0x455d780
            get => true;
        }

        // PORTED_RVA: 0x4554704
        protected FollowAbstractLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _elapsedTime = PathFindingRate;
            _isPlayer = context.Player.Character == owner;
            TargetObject = (LocationObjectModel)target;
            _location = context.LocationModel;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _smoothStartMovementTimeStat = Character.Stats["smooth_start_movement_time"];
        }

        // PORTED_RVA: 0x455be8c
        protected override void OnInit()
        {
            if (!_isPlayer)
            {
                Vector3 targetPosition = TargetObject.TryGetProperty("follow_target_transform", out IPrimitiveProperty<Transform> targetTransformProperty)
                    ? targetTransformProperty.Value.position
                    : TargetObject.Position;
                DirectionOffset = targetPosition - Character.Position;
                _directionOffsetAngle = UnityEngine.Random.Range(11, 60) * 5;
                _smoothMovementStarted = false;
                _elapsedTimeFromStart = 0.0;
            }

            Character.States.Deactivate("default");
            _cancelled.Changed += OnCancelled;
            Character.WeaponCell.Changed += OnCharacterWeaponCellChanged;
            UpdateWeaponRange();
        }

        // PORTED_RVA: 0x455c23c
        private void UpdateWeaponRange()
        {
            float attackRange = GetAttackRange();
            if (Math.Abs(attackRange - _weaponRangeOrigin) < 0.001f)
            {
                return;
            }

            _weaponRangeOrigin = attackRange;
            UpdateDirectionOffset(attackRange);
        }

        // PORTED_RVA: 0x455c2e0
        private void UpdateDirectionOffset(float weaponRange)
        {
            if (DirectionOffset.magnitude <= weaponRange)
            {
                DirectionOffset = Vector3.zero;
                return;
            }

            DirectionOffset.y = 0f;
            DirectionOffset = Quaternion.Euler(0f, _directionOffsetAngle, 0f) * DirectionOffset.normalized * (weaponRange * 0.9f);
        }

        // PORTED_RVA: 0x455c4a4
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x455c4a8
        protected virtual float GetAttackRange()
        {
            return _context.References.WeaponStatAmounts["attack_range"].Generate(_context.Player, Character.Weapon, Character.WeaponStack);
        }

        // PORTED_RVA: 0x455c5e4
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x455c62c
        private void OnCharacterWeaponCellChanged(IInventoryCell _)
        {
            UpdateWeaponRange();
        }

        // PORTED_RVA: 0x455c630
        public override void Update(double deltaTime)
        {
            if (_path == null && CheckStuckOffNavMesh && IsCharacterStuck() && !TryUnstuckCharacter())
            {
                Complete();
                return;
            }

            Vector3 currentPosition = Character.Position;
            Vector3 followPosition = TargetObject is CharacterModel targetCharacter
                ? targetCharacter.GetPointToFollow(currentPosition)
                : GetClosestTargetPosition();
            Vector3 targetPosition = TargetObject is CharacterModel targetChar
                ? targetChar.Position
                : GetClosestTargetPosition();
            float sqrWeaponRange = _weaponRangeOrigin * _weaponRangeOrigin;

            _elapsedTime += deltaTime;
            _elapsedTimeFromStart += deltaTime;

            if ((!IsCharacterCloseToBridge() || _path == null) && _elapsedTime >= PathFindingRate)
            {
                Vector3[] directPath = FindPath(currentPosition, targetPosition);
                float directSqrDist = GetSqrDist(directPath);

                Vector3 offsetTargetPosition = followPosition + DirectionOffset;
                Vector3[] offsetPath = (offsetTargetPosition - targetPosition).sqrMagnitude >= 9.9999994E-11f
                    ? FindPath(currentPosition, offsetTargetPosition)
                    : directPath;

                _path = offsetPath;
                if (directPath != null && GetSqrDist(_path) - directSqrDist > sqrWeaponRange && directPath.Length > 1)
                {
                    _path = directPath;
                }

                _nextWaypointIndex = 1;
                if (_path == null || _path.Length < 2)
                {
                    if (!(TargetObject is CharacterModel) && !IsTargetInWeaponRange(currentPosition, sqrWeaponRange))
                    {
                        DirectionOffset = Vector3.zero;
                        return;
                    }

                    Complete();
                    return;
                }

                _elapsedTime -= (int)(_elapsedTime / PathFindingRate) * PathFindingRate;
            }

            float speed = UpdateMovementSpeed(GetDpadSpeed());
            if (_path == null || _nextWaypointIndex >= _path.Length)
            {
                return;
            }

            Vector3 waypoint = _path[_nextWaypointIndex];
            Vector3 toWaypoint = waypoint - currentPosition;
            float sqrDistToWaypoint = toWaypoint.sqrMagnitude;
            float step = speed * (float)deltaTime;

            Vector3 nextPosition;
            if (sqrDistToWaypoint == 0f || (step >= 0f && sqrDistToWaypoint <= step * step))
            {
                nextPosition = waypoint;
            }
            else
            {
                float dist = (float)Math.Sqrt(sqrDistToWaypoint);
                nextPosition = currentPosition + toWaypoint / dist * step;
            }

            float rotY = Character.Rotation.y;
            Vector3 moveDelta = nextPosition - currentPosition;
            if (moveDelta.sqrMagnitude > 0f)
            {
                rotY = moveDelta.AngleXZ();
            }

            Vector3 toTarget = targetPosition - nextPosition;
            bool isTargetInRange = TargetObject is CharacterModel
                ? toTarget.sqrMagnitude <= sqrWeaponRange
                : IsTargetInWeaponRange(nextPosition, sqrWeaponRange);

            bool shouldComplete;
            if (isTargetInRange && DoesntIntersectLayerColliders(nextPosition, toTarget))
            {
                shouldComplete = true;
            }
            else
            {
                if ((nextPosition - waypoint).sqrMagnitude <= 0f)
                {
                    _nextWaypointIndex++;
                    if (_nextWaypointIndex == _path.Length)
                    {
                        if (TargetObject is CharacterModel)
                        {
                            shouldComplete = true;
                            goto MoveAndUpdate;
                        }

                        DirectionOffset = Vector3.zero;
                        return;
                    }
                }

                shouldComplete = false;
            }

        MoveAndUpdate:
            Character.Move(nextPosition, new Vector3(0f, rotY, 0f), true, false, true);
            CallOnUpdate(deltaTime);

            if (shouldComplete)
            {
                _followed = true;
                Complete();
            }
        }

        // PORTED_RVA: 0x455cce4
        private bool IsCharacterStuck()
        {
            return !_location.CheckPointOnNavMesh(Character.Position, ignoreYPosition: true);
        }

        // PORTED_RVA: 0x455d114
        private bool IsCharacterCloseToBridge()
        {
            return _location.CheckPointCloseToBridge(Character.Position);
        }

        // PORTED_RVA: 0x455cd38
        private bool TryUnstuckCharacter()
        {
            var result = _location.FindNearestPointOnNavMesh(Character.Position);
            if (!result.IsRight)
            {
                return false;
            }

            Character.SetPosition(result.AsRight, sendEvent: true, adjustYPosition: true, strictConfirm: true);
            return true;
        }

        // PORTED_RVA: 0x455d1b4
        private bool IsTargetInWeaponRange(Vector3 position, float sqrWeaponRange)
        {
            if (TargetObject.TryGetProperty("collider", out IPrimitiveProperty<Collider[]> colliderProperty) && colliderProperty.Value != null)
            {
                Collider[] colliders = colliderProperty.Value;
                for (int i = 0; i < colliders.Length; i++)
                {
                    Collider collider = colliders[i];
                    if (collider != null)
                    {
                        Vector3 closestPoint = collider.ClosestPoint(position);
                        if ((position - closestPoint).sqrMagnitude <= sqrWeaponRange)
                        {
                            return true;
                        }
                    }
                }

                return false;
            }

            return (position - TargetObject.Position).sqrMagnitude <= sqrWeaponRange;
        }

        // PORTED_RVA: 0x455d564
        private bool DoesntIntersectLayerColliders(Vector3 sourcePosition, Vector3 direction)
        {
            if (!Description.NeedToCheckRaycast)
            {
                return true;
            }

            Vector3 origin = sourcePosition + Vector3.up * 0.6f;
            float distance = direction.magnitude;
            return !Physics.Raycast(origin, direction.normalized, out _, distance, Description.AttackColliderLayerMask);
        }

        // PORTED_RVA: 0x455d788
        private static void DebugDrawWallCheck(Vector3 sourcePosition, Vector3 direction)
        {
            Debug.DrawRay(sourcePosition + Vector3.up * 0.6f, direction);
        }

        // PORTED_RVA: 0x455d890
        private void DrawPath()
        {
            if (_path == null)
            {
                return;
            }

            for (int i = 0; i < _path.Length; i++)
            {
                if (i + 1 < _path.Length)
                {
                    Debug.DrawLine(_path[i], _path[i + 1]);
                }
            }

            Debug.DrawLine(_path[0], _path[0] + Vector3.up);
        }

        // PORTED_RVA: 0x455d158
        private static float GetSqrDist(Vector3[] sPath)
        {
            float sqrDist = 0f;
            if (sPath != null && sPath.Length > 1)
            {
                for (int i = 1; i < sPath.Length; i++)
                {
                    sqrDist += (sPath[i] - sPath[i - 1]).sqrMagnitude;
                }
            }

            return sqrDist;
        }

        // PORTED_RVA: 0x455ced0
        private Vector3 GetClosestTargetPosition()
        {
            Vector3 targetPosition = TargetObject.TryGetProperty("follow_target_transform", out IPrimitiveProperty<Transform> targetTransformProperty)
                ? targetTransformProperty.Value.position
                : TargetObject.Position;

            if (TargetObject.TryGetProperty("runtime_diameter", out IPrimitiveProperty<float> runtimeDiameterProperty))
            {
                if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, runtimeDiameterProperty.Value, Character.AvatarDescription.AreaMask))
                {
                    return hit.position;
                }
            }

            return targetPosition;
        }

        // PORTED_RVA: 0x455da50
        protected virtual Vector3[] FindPath(Vector3 currentPosition, Vector3 targetPosition)
        {
            return _location.FindPath(currentPosition, targetPosition, areaMask: Character.AvatarDescription.AreaMask);
        }

        // PORTED_RVA: 0x455d428
        private float GetDpadSpeed()
        {
            double smoothTime = _smoothStartMovementTimeStat.GetAmount();
            float modifier = GetSpeedModifierAmount();
            if (!_smoothMovementStarted)
            {
                if (_elapsedTimeFromStart < smoothTime)
                {
                    return Math.Clamp((float)(_elapsedTimeFromStart / smoothTime), 0f, modifier);
                }

                _smoothMovementStarted = true;
            }

            return modifier;
        }

        // PORTED_RVA: 0x455da84
        protected virtual float GetSpeedModifierAmount()
        {
            return 1f;
        }

        // PORTED_RVA: 0x455da8c
        protected virtual float UpdateMovementSpeed(float dpadSpeed)
        {
            Character.SetDpadSpeed(dpadSpeed);
            return Character.GetSpeed();
        }

        // PORTED_RVA: 0x455dabc
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x455dba4
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
            Character.WeaponCell.Changed -= OnCharacterWeaponCellChanged;
        }
    }
}
