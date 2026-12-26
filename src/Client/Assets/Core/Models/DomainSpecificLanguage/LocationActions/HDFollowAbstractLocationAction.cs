// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HDFollowAbstractLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class HDFollowAbstractLocationAction : LocationActionBase<FollowLocationActionDescription>, ICharacterLocationAction, ILocationAction, ISerializableObject
    {
        private const int OFFSET_PATH_ITERATIONS = 10;
        private const float _pathFindingRate = 0.1f;
        private readonly CharacterModel _target;
        private readonly bool _isPlayer;
        private readonly LocationModel _location;
        private readonly IState _cancelled;
        private double _elapsedTime;
        private Vector3[] _path;
        private int _nextWaypointIndex;
        private bool _followed;
        private int _angle;
        private Vector3 _directionOffset;
        private bool _smoothMovementStarted;
        private double _elapsedTimeFromStart;
        private BattleContext _context;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4564a50
            get;
            // PORTED_RVA: 0x4564a58
            private set;
        }

        public bool Followed
        {
            // PORTED_RVA: 0x4564a60
            get => _followed;
        }

        // PORTED_RVA: 0x4564790
        public HDFollowAbstractLocationAction(FollowLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _elapsedTime = _pathFindingRate;
            _isPlayer = context.Player.Character == owner;
            _target = (CharacterModel)target;
            _location = context.LocationModel;
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _cancelled.Changed += OnCancelled;
        }

        // PORTED_RVA: 0x4564a68
        protected override void OnInit()
        {
            if (!_isPlayer)
            {
                _directionOffset = _target.Position - Character.Position;
                float attackRange = GetAttackRange();
                if (_directionOffset.magnitude <= attackRange)
                {
                    _directionOffset = Vector3.zero;
                }
                else
                {
                    _angle = UnityEngine.Random.Range(11, 60) * 5;
                    _directionOffset.y = 0f;
                    _directionOffset = Quaternion.Euler(0f, _angle, 0f) * _directionOffset.normalized * (attackRange * 0.9f);
                }

                _smoothMovementStarted = false;
                _elapsedTimeFromStart = 0.0;
            }

            Character.States.Deactivate("default");
        }

        // PORTED_RVA: 0x4564d6c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4564d70
        protected virtual float GetAttackRange()
        {
            return _context.References.WeaponStatAmounts["attack_range"].Generate(_context.Player, Character.Weapon, Character.WeaponStack);
        }

        // PORTED_RVA: 0x4564eac
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x4564ef4
        public override void Update(double deltaTime)
        {
            float attackRange = GetAttackRange();
            Vector3 currentPosition = Character.Position;
            Vector3 targetPosition = _target.Position;

            _elapsedTime += deltaTime;
            _elapsedTimeFromStart += deltaTime;

            if (_elapsedTime >= _pathFindingRate)
            {
                TryToFindPath(currentPosition, targetPosition, attackRange);
                _nextWaypointIndex = 1;
                if (PathNotFound(_path))
                {
                    Complete();
                    return;
                }

                _elapsedTime -= (int)(_elapsedTime / _pathFindingRate) * _pathFindingRate;
            }

            UpdateDpadSpeed();
            float speed = Character.GetSpeed();
            Vector3 waypoint = _path[_nextWaypointIndex];
            Vector3 toWaypoint = waypoint - currentPosition;
            float sqrDist = toWaypoint.sqrMagnitude;
            float step = speed * (float)deltaTime;

            Vector3 nextPosition;
            if (sqrDist == 0f || (step >= 0f && sqrDist <= step * step))
            {
                nextPosition = waypoint;
            }
            else
            {
                float dist = (float)Math.Sqrt(sqrDist);
                nextPosition = currentPosition + toWaypoint / dist * step;
            }

            float rotY = Character.Rotation.y;
            Vector3 moveDelta = nextPosition - currentPosition;
            if (moveDelta.sqrMagnitude > 0f)
            {
                rotY = moveDelta.AngleXZ();
            }

            Vector3 toTarget = targetPosition - nextPosition;
            bool shouldComplete;
            if (toTarget.magnitude <= attackRange && DoesntIntersectLayerColliders(nextPosition, toTarget))
            {
                shouldComplete = true;
            }
            else if ((nextPosition - waypoint).magnitude <= 0f)
            {
                _nextWaypointIndex++;
                shouldComplete = _nextWaypointIndex == _path.Length;
            }
            else
            {
                shouldComplete = false;
            }

            Character.Move(nextPosition, new Vector3(0f, rotY, 0f), true, false, true);
            CallOnUpdate(deltaTime);

            if (shouldComplete)
            {
                _followed = true;
                Complete();
            }
        }

        // PORTED_RVA: 0x4565754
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

        // PORTED_RVA: 0x45653ac
        private void TryToFindPath(Vector3 currentPosition, Vector3 targetPosition, float weaponRange)
        {
            Vector3[] directPath = FindPath(currentPosition, targetPosition);
            _path = FindPath(currentPosition, targetPosition + _directionOffset);

            if (PathNotFound(directPath))
            {
                if (PathNotFound(_path))
                {
                    for (int angle = UnityEngine.Random.Range(0, 36); angle <= 360; angle += 36)
                    {
                        if (FindOffsetPath(targetPosition, currentPosition, weaponRange, angle))
                        {
                            return;
                        }
                    }

                    return;
                }
            }
            else if (PathNotFound(_path))
            {
                if (GetDist(_path) - GetDist(directPath) > weaponRange * weaponRange && directPath.Length > 1)
                {
                    _path = directPath;
                }
                return;
            }
            else if (GetDist(_path) - GetDist(directPath) > weaponRange * weaponRange && directPath.Length > 1)
            {
                _path = directPath;
            }
        }

        // PORTED_RVA: 0x4565970
        private static bool PathNotFound(Vector3[] path)
        {
            return path == null || path.Length < 2;
        }

        // PORTED_RVA: 0x456598c
        private bool FindOffsetPath(Vector3 targetPosition, Vector3 sourcePosition, float weaponRange, int angle)
        {
            _directionOffset = targetPosition - sourcePosition;
            if (_directionOffset.magnitude <= weaponRange)
            {
                _directionOffset = Vector3.zero;
            }
            else
            {
                _directionOffset.y = 0f;
                _directionOffset = Quaternion.Euler(0f, angle, 0f) * _directionOffset.normalized * (weaponRange * 0.9f);
            }

            _path = FindPath(sourcePosition, targetPosition - _directionOffset);
            return _path != null && _path.Length > 1;
        }

        // PORTED_RVA: 0x4565be4
        private float GetDist(Vector3[] sPath)
        {
            float dist = 0f;
            if (sPath != null && sPath.Length > 1)
            {
                for (int i = 1; i < sPath.Length; i++)
                {
                    dist += (sPath[i] - sPath[i - 1]).sqrMagnitude;
                }
            }

            return dist;
        }

        // PORTED_RVA: 0x4565c40
        protected virtual Vector3[] FindPath(Vector3 currentPosition, Vector3 targetPosition)
        {
            return _location.FindPath(currentPosition, targetPosition, areaMask: Character.AvatarDescription.AreaMask);
        }

        // PORTED_RVA: 0x456556c
        private void UpdateDpadSpeed()
        {
            double smoothTime = Character.Stats["smooth_start_movement_time"].GetAmount();
            float speedModifier = GetSpeedModifierAmount();
            if (!_smoothMovementStarted)
            {
                if (_elapsedTimeFromStart < smoothTime)
                {
                    speedModifier = (float)Math.Min(GetSpeedModifierAmount(), (float)(_elapsedTimeFromStart / smoothTime));
                }
                else
                {
                    _smoothMovementStarted = true;
                }
            }

            Character.SetDpadSpeed(speedModifier);
        }

        // PORTED_RVA: 0x4565c74
        protected virtual float GetSpeedModifierAmount()
        {
            return 1f;
        }

        // PORTED_RVA: 0x4565c7c
        protected override void Completed()
        {
            base.Completed();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x4565d64
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelled;
        }
    }
}
