// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyPenAvatarController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public class EasterTurkeyPenAvatarController : MonoBehaviour
    {
        private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
        private static readonly int MoveMode = Animator.StringToHash("MoveMode");
        private static readonly int BootsSpeed = Animator.StringToHash("BootsSpeed");
        private const string IdleAnim = "movement_free_eat";
        private const string WalkAnim = "Movement";
        private const string PeckAnim = "movement_free_eat";
        private EasterTurkeyStructureContainer _container;
        private Transform _root;
        private Animator _animator;
        private int _currentPointIndex = -1;
        private float _waitTimer;
        private bool _isInitialized;
        private bool _isPecking;
        private bool _hasStartedWalking;
        private bool _isRunningToAwayPoint;
        private bool _isWaitingAtAwayPoint;
        private bool _isReturningFromAwayPoint;
        private float _awayTimer;
        private int _idleHash;
        private int _walkHash;
        private int _peckHash;
        private int _currentPlayedHash = -1;

        // PORTED_RVA: 0x486a66c
        public bool HasStartedWalking => _hasStartedWalking;

        // PORTED_RVA: 0x486a674
        public void Init(EasterTurkeyStructureContainer container)
        {
            _container = container;
            _root = container != null && container.PenTurkeyRoot != null ? container.PenTurkeyRoot : transform;
            _animator = container != null ? container.PenTurkeyAnimator : null;

            if (_animator != null)
            {
                _idleHash = Animator.StringToHash(IdleAnim);
                _walkHash = Animator.StringToHash(WalkAnim);
                _peckHash = Animator.StringToHash(PeckAnim);
                _animator.applyRootMotion = false;
                _animator.SetInteger(MoveSpeed, 1);
                _animator.SetInteger(MoveMode, 1);
                _animator.SetFloat(BootsSpeed, 0.5f);
            }

            Transform spawnPoint = container != null ? container.GetPenTurkeySpawnPointOrDefault() : null;
            if (spawnPoint != null && _root != null)
            {
                _root.position = spawnPoint.position;
                _root.rotation = spawnPoint.rotation;
            }

            _currentPointIndex = GetInitialPointIndex();
            _waitTimer = 0f;
            _awayTimer = 0f;
            _isPecking = false;
            _hasStartedWalking = false;
            _isRunningToAwayPoint = false;
            _isWaitingAtAwayPoint = false;
            _isReturningFromAwayPoint = false;
            _isInitialized = true;
        }

        // PORTED_RVA: 0x486ab4c
        public void SetInitialIdle()
        {
            if (!_isInitialized || _root == null || _hasStartedWalking)
            {
                return;
            }

            Transform spawnPoint = _container != null ? _container.GetPenTurkeySpawnPointOrDefault() : null;
            if (spawnPoint != null)
            {
                _root.position = spawnPoint.position;
                _root.rotation = spawnPoint.rotation;
            }

            _isPecking = false;
            _waitTimer = 0f;
            ResetAwayState();
            PlayIdle();
        }

        // PORTED_RVA: 0x486ace0
        public void SetWorking()
        {
            if (!_isInitialized || _root == null)
            {
                return;
            }

            if (_container != null && _container.PenTurkeyMovePoints != null && _container.PenTurkeyMovePoints.Length != 0)
            {
                if (_currentPointIndex < 0 || _currentPointIndex >= _container.PenTurkeyMovePoints.Length)
                {
                    _currentPointIndex = GetInitialPointIndex();
                }

                _waitTimer = 0f;
                _isPecking = false;
                _hasStartedWalking = true;
                ResetAwayState();
                PlayWalk();
                return;
            }

            PlayIdle();
        }

        // PORTED_RVA: 0x486ae24
        public void MoveAwayAndReturn(float delaySeconds)
        {
            if (!_isInitialized || _root == null || _container == null || _container.AwayTurkeyPoint == null)
            {
                return;
            }

            _waitTimer = 0f;
            _isPecking = false;
            _isRunningToAwayPoint = true;
            _isWaitingAtAwayPoint = false;
            _isReturningFromAwayPoint = false;
            _awayTimer = Mathf.Max(0.01f, delaySeconds);
            PlayWalk();
        }

        // PORTED_RVA: 0x486af38
        private void Update()
        {
            if (!_isInitialized || _root == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            if (_isRunningToAwayPoint)
            {
                TickRunToAway(deltaTime);
            }
            else if (_isWaitingAtAwayPoint)
            {
                TickWaitAtAway(deltaTime);
            }
            else if (_isReturningFromAwayPoint)
            {
                TickReturnFromAway(deltaTime);
            }
            else if (_hasStartedWalking)
            {
                TickWorking(deltaTime);
            }
        }

        // PORTED_RVA: 0x486b048
        private void TickRunToAway(float deltaTime)
        {
            Transform awayPoint = _container != null ? _container.AwayTurkeyPoint : null;
            if (awayPoint == null)
            {
                ResetAwayState();
                return;
            }

            bool arrived = MoveTowardsPoint(awayPoint.position, _container.PenTurkeyAwayMoveSpeed, deltaTime);
            PlayWalk();
            if (!arrived)
            {
                return;
            }

            _isRunningToAwayPoint = false;
            _isWaitingAtAwayPoint = true;
            PlayIdle();
        }

        // PORTED_RVA: 0x486b158
        private void TickWaitAtAway(float deltaTime)
        {
            _awayTimer -= deltaTime;
            if (_awayTimer > 0f)
            {
                return;
            }

            _awayTimer = 0f;
            _isWaitingAtAwayPoint = false;
            _isReturningFromAwayPoint = true;
            PlayWalk();
        }

        // PORTED_RVA: 0x486b180
        private void TickReturnFromAway(float deltaTime)
        {
            Transform spawnPoint = _container != null ? _container.GetPenTurkeySpawnPointOrDefault() : null;
            if (spawnPoint != null)
            {
                bool arrived = MoveTowardsPoint(spawnPoint.position, _container.PenTurkeyAwayMoveSpeed, deltaTime);
                PlayWalk();
                if (!arrived)
                {
                    return;
                }

                _isReturningFromAwayPoint = false;
                _isPecking = false;
                _waitTimer = 0f;
            }
            else
            {
                _isReturningFromAwayPoint = false;
            }

            MoveToNextRandomPointIndex();
            PlayWalk();
        }

        // PORTED_RVA: 0x486b298
        private void TickWorking(float deltaTime)
        {
            if (_container == null || _container.PenTurkeyMovePoints == null || _container.PenTurkeyMovePoints.Length == 0)
            {
                PlayIdle();
                return;
            }

            if (_waitTimer > 0f)
            {
                _waitTimer -= deltaTime;
                if (_waitTimer > 0f)
                {
                    return;
                }

                _waitTimer = 0f;
                _isPecking = false;
                MoveToNextRandomPointIndex();
                PlayWalk();
                return;
            }

            Transform currentPoint = GetCurrentPoint();
            if (currentPoint == null)
            {
                MoveToNextRandomPointIndex();
                PlayWalk();
                return;
            }

            if (MoveTowardsPoint(currentPoint.position, _container.PenTurkeyMoveSpeed, deltaTime))
            {
                if (_isPecking)
                {
                    return;
                }

                _isPecking = true;
                _waitTimer = GetRandomDuration(_container.PenTurkeyPeckDurationMin, _container.PenTurkeyPeckDurationMax);
                PlayPeck();
                return;
            }

            PlayWalk();
        }

        // PORTED_RVA: 0x486b464
        private bool MoveTowardsPoint(Vector3 targetPosition, float speed, float deltaTime)
        {
            Vector3 currentPosition = _root.position;
            float clampedSpeed = Mathf.Max(0.01f, speed);
            Vector3 nextPosition = Vector3.MoveTowards(currentPosition, targetPosition, clampedSpeed * deltaTime);

            Vector3 diff = targetPosition - currentPosition;
            if (diff.sqrMagnitude > 0.0001f)
            {
                Vector3 flatDir = new Vector3(diff.x, 0f, diff.z);
                if (flatDir.sqrMagnitude > 0.0001f)
                {
                    Vector3 normalizedDir = flatDir.normalized;
                    _root.rotation = Quaternion.LookRotation(normalizedDir, Vector3.up);
                }
            }

            _root.position = nextPosition;
            return Vector3.Distance(nextPosition, targetPosition) <= 0.02f;
        }

        // PORTED_RVA: 0x486b94c
        private Transform GetCurrentPoint()
        {
            if (_container == null || _container.PenTurkeyMovePoints == null || _container.PenTurkeyMovePoints.Length == 0)
            {
                return null;
            }

            if (_currentPointIndex < 0 || _currentPointIndex >= _container.PenTurkeyMovePoints.Length)
            {
                _currentPointIndex = GetInitialPointIndex();
            }

            return _container.PenTurkeyMovePoints[_currentPointIndex];
        }

        // PORTED_RVA: 0x486aa54
        private int GetInitialPointIndex()
        {
            if (_container == null || _container.PenTurkeyMovePoints == null || _container.PenTurkeyMovePoints.Length == 0)
            {
                return -1;
            }

            int length = _container.PenTurkeyMovePoints.Length;
            if (length == 1)
            {
                return 0;
            }

            int favoriteIndex = GetFavoritePointIndex();
            if (favoriteIndex >= 0 && Random.value < Mathf.Clamp01(_container.PenTurkeyFavoritePointChance))
            {
                return favoriteIndex;
            }

            return Random.Range(0, length);
        }

        // PORTED_RVA: 0x486b79c
        private void MoveToNextRandomPointIndex()
        {
            if (_container == null || _container.PenTurkeyMovePoints == null || _container.PenTurkeyMovePoints.Length == 0)
            {
                return;
            }

            int length = _container.PenTurkeyMovePoints.Length;
            if (length == 1)
            {
                _currentPointIndex = 0;
                return;
            }

            int favoriteIndex = GetFavoritePointIndex();
            bool skipFavorite = false;
            if (favoriteIndex >= 0 && favoriteIndex != _currentPointIndex)
            {
                if (Random.value < Mathf.Clamp01(_container.PenTurkeyFavoritePointChance))
                {
                    _currentPointIndex = favoriteIndex;
                    return;
                }

                skipFavorite = length > 2;
            }

            int candidateCount = 0;
            for (int i = 0; i < length; i++)
            {
                if (i != _currentPointIndex && (!skipFavorite || i != favoriteIndex))
                {
                    candidateCount++;
                }
            }

            if (candidateCount > 0)
            {
                int selectedOffset = Random.Range(0, candidateCount);
                for (int i = 0; i < length; i++)
                {
                    if (i != _currentPointIndex && (!skipFavorite || i != favoriteIndex))
                    {
                        if (selectedOffset == 0)
                        {
                            _currentPointIndex = i;
                            return;
                        }

                        selectedOffset--;
                    }
                }
            }

            if (favoriteIndex >= 0 && favoriteIndex != _currentPointIndex)
            {
                _currentPointIndex = favoriteIndex;
            }
            else
            {
                _currentPointIndex = (_currentPointIndex + 1) % length;
            }
        }

        // PORTED_RVA: 0x486ba7c
        private int GetFavoritePointIndex()
        {
            if (_container == null || _container.PenTurkeyFavoritePoint == null || _container.PenTurkeyMovePoints == null)
            {
                return -1;
            }

            for (int i = 0; i < _container.PenTurkeyMovePoints.Length; i++)
            {
                if (_container.PenTurkeyMovePoints[i] == _container.PenTurkeyFavoritePoint)
                {
                    return i;
                }
            }

            return -1;
        }

        // PORTED_RVA: 0x486ac90
        private void ResetAwayState()
        {
            _isRunningToAwayPoint = false;
            _isWaitingAtAwayPoint = false;
            _isReturningFromAwayPoint = false;
            _awayTimer = 0f;
        }

        // PORTED_RVA: 0x486ba24
        private static float GetRandomDuration(float min, float max)
        {
            return min > max ? Random.Range(max, min) : Random.Range(min, max);
        }

        // PORTED_RVA: 0x486aca0
        private void PlayIdle()
        {
            PlayStateSafe(_idleHash, IdleAnim);
        }

        // PORTED_RVA: 0x486ade4
        private void PlayWalk()
        {
            PlayStateSafe(_walkHash, WalkAnim);
        }

        // PORTED_RVA: 0x486ba3c
        private void PlayPeck()
        {
            PlayStateSafe(_peckHash, PeckAnim);
        }

        // PORTED_RVA: 0x486bb98
        private void PlayStateSafe(int stateHash, string stateName)
        {
            if (_animator == null || !_animator.isActiveAndEnabled || !_animator.HasState(0, stateHash) || _currentPlayedHash == stateHash)
            {
                return;
            }

            _currentPlayedHash = stateHash;
            _animator.Play(stateHash, 0, 0f);
        }

        // PORTED_RVA: 0x486bc78
        public EasterTurkeyPenAvatarController()
        {
        }
    }
}
