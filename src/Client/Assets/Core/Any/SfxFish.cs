// PORTED_CLASS: Assets.Core.Any.SfxFish
#pragma warning disable 0169, 0414
using System.Collections.Generic;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;

namespace Assets.Core.Any
{
    public class SfxFish
    {
        private const string StartSfxId = "prefab_sfx_WaterImpactMedium";
        private readonly SfxFishContainer _container;
        private readonly GameManager _manager;
        private readonly int _animatorSwimSpeed;
        private int _nextWaypointIndex;
        private int _animatorDeathAnimation;
        private Vector2 _nextWaypointVector2;
        private Vector3 _nextWaypointVector3;
        private float _hungryTime;
        private bool _hasFeed;
        private bool _swimToFeed;
        private bool _isMobile;
        private Vector3 _moveDirection;
        private float _yawMoveVelocity;
        private float _speed;
        private float _speedTarget;
        private bool _dead;
        private Vector3 _transformPosition;
        private float _timeToJump;
        private float _heigh;
        private GameObject _startSfxGo;
        private float _oldY;
        private float _yawSpeed;
        private float _pitchSpeed;
        private Vector3 _targetPointPosition;

        // PORTED_RVA: 0x532612c
        public SfxFish(GameManager manager, SfxFishContainer container, List<SfxFishWaypoint> waypoints, bool isMobile = true, float depth = -1f, float depthRange = 0.25f)
        {
            _manager = manager;
            _container = container;
            _animatorSwimSpeed = Animator.StringToHash("SwimSpeed");
            _animatorDeathAnimation = Animator.StringToHash("DeathAnimation");
            Vector3 wpPos = waypoints[Random.Range(0, waypoints.Count)].Transform.position;
            _heigh = depth + Random.Range(-0.5f * depthRange, 0.5f * depthRange);
            _container.Rigidbody.position = new Vector3(wpPos.x, wpPos.y + _heigh, wpPos.z);
            _container.transform.rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
            _nextWaypointIndex = Random.Range(0, waypoints.Count);
            _container.Rigidbody.useGravity = false;
            _container.Rigidbody.constraints = RigidbodyConstraints.FreezeRotationZ;
            _container.Rigidbody.linearDamping = 2f;
            _container.Rigidbody.angularDamping = 4f;
            GenerateRandomJumpTime();
            _startSfxGo = manager.LoadManager.GetLoader(LoaderType.Sfx).Get<GameObject>(StartSfxId);
            _isMobile = isMobile;
            _oldY = -1f;
            _speed = 1f;
            _speedTarget = 1f;
        }

        // PORTED_RVA: 0x5326430
        private void GenerateRandomJumpTime()
        {
            _timeToJump = Random.Range(15f, 70f);
        }

        // PORTED_RVA: 0x5326458
        public void Feed()
        {
            _hasFeed = true;
        }

        // PORTED_RVA: 0x5326464
        public void FixedUpdate()
        {
            if (_dead || !_isMobile)
            {
                _container.Rigidbody.linearDamping = 8f;
                return;
            }

            _container.Rigidbody.AddForce(_container.Transform.forward * _speed);
            _container.Rigidbody.AddForce(_moveDirection.normalized);
            if (Mathf.Abs(_yawSpeed) > 0.5f)
            {
                float force = Mathf.Sign(_yawSpeed) * Mathf.Max(Mathf.Abs(_yawSpeed), 1f);
                _container.Rigidbody.AddForceAtPosition(
                    _container.Transform.right * force * 0.3f,
                    _container.Transform.position + _container.Transform.forward);
            }

            Vector3 pos = _container.Rigidbody.position;
            if (pos.y > 0f)
            {
                _container.Rigidbody.AddForce(Physics.gravity * Mathf.Abs(pos.y - _heigh));
            }

            Vector3 velocity = _container.Rigidbody.linearVelocity;
            if (velocity.x != 0f || velocity.z != 0f)
            {
                _container.Rigidbody.rotation = Quaternion.LookRotation(velocity);
            }
        }

        // PORTED_RVA: 0x5326814
        public void Update(List<SfxFishWaypoint> waypoints)
        {
            if (!_isMobile)
            {
                return;
            }

            if (_dead)
            {
                UpdateDead(waypoints);
                return;
            }

            UpdateNextWaypoint(waypoints);
            UpdateSpeed();
            UpdateMovement();
            UpdateJump();
        }

        // PORTED_RVA: 0x53270d0
        private void UpdateDead(List<SfxFishWaypoint> waypoints)
        {
            _container.Rigidbody.AddForce(Physics.gravity * _container.Rigidbody.position.y);
        }

        // PORTED_RVA: 0x5326864
        private void UpdateNextWaypoint(List<SfxFishWaypoint> waypoints)
        {
            _hungryTime = Mathf.MoveTowards(_hungryTime, 0f, Time.deltaTime);
            if (_hasFeed && Mathf.Approximately(_hungryTime, 0f))
            {
                _hasFeed = false;
                _hungryTime = Random.Range(5, 10);
                List<int> feeders = new List<int>();
                for (int i = 0; i < waypoints.Count; i++)
                {
                    if (waypoints[i].IsFeeder)
                    {
                        feeders.Add(i);
                    }
                }

                _nextWaypointIndex = feeders[Random.Range(0, feeders.Count - 1)];
                _swimToFeed = true;
            }

            SfxFishWaypoint waypoint = waypoints[_nextWaypointIndex];
            _targetPointPosition = waypoint.Transform.position;
            _nextWaypointVector3 = _targetPointPosition - _container.Rigidbody.position;
            _nextWaypointVector2 = new Vector2(_nextWaypointVector3.x, _nextWaypointVector3.z);
            if (_nextWaypointVector2.magnitude < waypoint.Radius)
            {
                _nextWaypointIndex = Random.Range(0, waypoints.Count - 1);
                _swimToFeed = false;
                _targetPointPosition.y = Random.Range(_heigh, 0f);
            }
        }

        // PORTED_RVA: 0x5326fac
        private void UpdateJump()
        {
            if (_timeToJump > 0f)
            {
                _timeToJump -= Time.deltaTime;
                return;
            }

            if (!_container.Jumping)
            {
                return;
            }

            GenerateRandomJumpTime();
            _container.Rigidbody.AddForce(Vector3.up * 8f + _container.Rigidbody.transform.forward * 5f, ForceMode.VelocityChange);
        }

        // PORTED_RVA: 0x5326bc4
        private void UpdateSpeed()
        {
            if (_swimToFeed)
            {
                _speedTarget = 2f;
            }
            else if (Mathf.Approximately(_speed, _speedTarget))
            {
                _speedTarget = Random.Range(0.5f, 1.5f);
            }

            _speed = Mathf.MoveTowards(_speed, _speedTarget, Time.deltaTime * 0.5f);
        }

        // PORTED_RVA: 0x5326cc4
        private void UpdateMovement()
        {
            _moveDirection = _targetPointPosition - _container.Rigidbody.position;
            _yawSpeed = Vector3.Dot(_container.Transform.right, _moveDirection.normalized);
            _pitchSpeed = Vector3.Dot(_container.Transform.up, _moveDirection.normalized);
            _container.Animator.SetFloat(_animatorSwimSpeed, _container.Rigidbody.linearVelocity.magnitude);
            UpdateSplash(_container.Rigidbody.position);
        }

        // PORTED_RVA: 0x5327174
        private void UpdateSplash(Vector3 position)
        {
            if (Mathf.Sign(_oldY) == Mathf.Sign(position.y))
            {
                return;
            }

            SfxInstanceController sfx = Object.Instantiate(_startSfxGo, _container.Transform.parent).GetComponent<SfxInstanceController>();
            sfx.SetSelfDestruction(true);
            sfx.Play(new Vector3(position.x, 0f, position.z), Quaternion.identity, null);
            GameManager.Instance.SoundManager.PlaySound("sounds_fishing_fish_play", _container.Transform);
            _oldY = position.y;
        }

        // PORTED_RVA: 0x5327450
        public void Enable()
        {
            _container.Rigidbody.gameObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5327480
        public void Disable()
        {
            _container.Rigidbody.gameObject.SetSafeActive(false);
        }

        // PORTED_RVA: 0x53274b0
        public void DeathAnimation()
        {
            if (!_dead)
            {
                _container.Collider.enabled = true;
                _container.Animator.SetTrigger(_animatorDeathAnimation);
                _dead = true;
            }
        }

        // PORTED_RVA: 0x532750c
        public void Dispose()
        {
        }
    }
}
