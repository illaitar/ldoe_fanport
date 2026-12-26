// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.DroneEquipmentController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

namespace Assets.Core.Game.Battle.Equipment
{
    public class DroneEquipmentController : global::Assets.Core.Game.Battle.Equipment.EquipmentController
    {
        public float FollowPositionLerpSpeed;
        public float AttackingRotationLerpSpeed;
        public float FollowingRotationLerpSpeed;
        public float FlyOutDuration;
        public global::UnityEngine.AnimationCurve FlyOutSpeedCurve;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector3 Offset;
        public global::UnityEngine.Vector3 FloatingAmplitude;
        public global::UnityEngine.Vector3 FloatingFrequency;
        public global::UnityEngine.Vector3 FloatingPhase;
        [global::UnityEngine.SpaceAttribute]
        public string DroneStartSoundName = "sound_drone_start";
        public string DroneFlySoundName = "sound_drone_idle";
        public string droneStopSoundName = "sound_drone_stop";
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateUnityEvent _droneStateUnityEvent;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.TweenAnimation[] _propelersAnimations;
        private global::Assets.Core.Game.Battle.Character.CharacterContainer _characterContainer;
        private global::Assets.Core.Game.Battle.Character.CharacterController _characterController;
        private global::Assets.Core.Models.Characters.CharacterModel _characterModel;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Battle.Equipment.DroneLifetimeController _droneLifetimeController;
        private global::Assets.Core.Models.State.IState _attackingState;
        private global::UnityEngine.Transform _target;
        private global::System.Action _currentStateAction = () => { };
        private global::Assets.Core.Manager.Audio.ISoundUnit _droneStartSoundUnit;
        private global::Assets.Core.Manager.Audio.ISoundUnit _droneFlySoundUnit;
        private global::Assets.Core.Manager.Audio.ISoundUnit _droneStopSoundUnit;
        private global::UnityEngine.Coroutine _adjustRotationCoroutine;
        private bool _isFollowing;
        private global::UnityEngine.Vector3 _lastDespawnPosition;
        private float _despawnElapsedTime;

        // PORTED_RVA: 0x4aa8560
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, global::Assets.Core.Game.Battle.Character.CharacterController characterController, global::Assets.Core.Game.Battle.Character.CharacterContainer container, bool isUi = false)
        {
            base.Init(manager, stack, characterController, container, isUi);
            _characterContainer = container;
            _target = _characterContainer.transform;
            _characterController = characterController;
            _characterModel = _characterController.Model;
            _attackingState = _characterModel.States["attacking"];
            _currentStateAction = SpawnAnimationStateAction;
            _manager = manager;
            var droneDescription = manager.Player.References.DronesDescription.GetDroneDescriptionByWeaponStackId(stack.GetDescription().Id);
            _droneLifetimeController = new global::Assets.Core.Game.Battle.Equipment.DroneLifetimeController(_manager, _droneStateUnityEvent, droneDescription);
            _droneLifetimeController.Activate();
            if (!characterController.StartPositionIsSet)
            {
                _characterController.StartPositionSet += OnStartPositionSet;
            }
            for (int i = 0; i < _propelersAnimations.Length; i++)
            {
                _propelersAnimations[i].Play();
            }
        }

        // PORTED_RVA: 0x4aa8b30
        public void SetAmplitude(global::UnityEngine.Vector3 amplitude)
        {
            FloatingAmplitude = amplitude;
        }

        // PORTED_RVA: 0x4aa8b3c
        public void SetFollowingRotationLerpSpeed(float speed)
        {
            FollowingRotationLerpSpeed = speed;
        }

        // PORTED_RVA: 0x4aa8b44
        private void OnStartPositionSet(global::Assets.Core.Game.Battle.Character.CharacterController character)
        {
            ConstrainPosition();
        }

        // PORTED_RVA: 0x4aa8b48
        private void ConstrainPosition()
        {
            CachedTransform.position = _target.position;
        }

        // PORTED_RVA: 0x4aa8b88
        private void LateUpdate()
        {
            _currentStateAction();
        }

        // PORTED_RVA: 0x4aa8ba8
        private void SpawnAnimationStateAction()
        {
            _droneStartSoundUnit = _manager.SoundManager.PlaySound(DroneStartSoundName, transform);
            _droneFlySoundUnit = _manager.SoundManager.PlaySound(DroneFlySoundName, transform);
            _currentStateAction = FollowTargetStateAction;
        }

        // PORTED_RVA: 0x4aa8cd0
        private void FollowTargetStateAction()
        {
            if (_characterModel.ContainsVar("drone_despawn"))
            {
                _currentStateAction = DespawnAnimationStateAction;
                return;
            }

            FollowAndRotate();
        }

        // PORTED_RVA: 0x4aa8d8c
        private void FollowAndRotate()
        {
            if (!_isFollowing || _target == null)
            {
                return;
            }

            global::UnityEngine.Vector3 oscillation = GetOscillation(FloatingAmplitude, FloatingFrequency, FloatingPhase);
            CachedTransform.position = global::UnityEngine.Vector3.Lerp(
                CachedTransform.position,
                _target.position + Offset + oscillation,
                global::UnityEngine.Time.deltaTime * FollowPositionLerpSpeed);

            if (_adjustRotationCoroutine != null)
            {
                return;
            }

            if (_attackingState.Activated)
            {
                _adjustRotationCoroutine = StartCoroutine(RotationAdjustment(2f));
            }
            else
            {
                CachedTransform.rotation = global::UnityEngine.Quaternion.Lerp(
                    CachedTransform.rotation,
                    _target.rotation,
                    global::UnityEngine.Time.deltaTime * FollowingRotationLerpSpeed);
            }
        }

        // PORTED_RVA: 0x4aa9204
        private void FollowDespawn()
        {
            if (!_isFollowing || _target == null)
            {
                return;
            }

            global::UnityEngine.Vector3 oscillation = GetOscillation(FloatingAmplitude, FloatingFrequency, FloatingPhase);
            float t = FlyOutSpeedCurve.Evaluate(_despawnElapsedTime / FlyOutDuration);
            CachedTransform.position = global::UnityEngine.Vector3.Lerp(_lastDespawnPosition, _target.position + Offset + oscillation, t);
            _despawnElapsedTime += global::UnityEngine.Time.deltaTime;
        }

        // PORTED_RVA: 0x4aa9398
        private void DespawnAnimationStateAction()
        {
            _currentStateAction = FollowDespawn;
            SetDespawn();
        }

        // PORTED_RVA: 0x4aa9424
        private void SetDespawn()
        {
            _droneStateUnityEvent.SetState("DroneDespawn");
            _droneFlySoundUnit?.Stop();
            _droneStopSoundUnit = _manager.SoundManager.PlaySound(droneStopSoundName, transform);
            _despawnElapsedTime = 0f;
            _lastDespawnPosition = CachedTransform.position;
        }

        // PORTED_RVA: 0x4aa9188
        private global::System.Collections.IEnumerator RotationAdjustment(float timeDuration)
        {
            while (timeDuration > 0f || _attackingState.Activated)
            {
                timeDuration -= global::UnityEngine.Time.deltaTime;
                CachedTransform.rotation = global::UnityEngine.Quaternion.Lerp(
                    CachedTransform.rotation,
                    _target.rotation,
                    global::UnityEngine.Time.deltaTime * AttackingRotationLerpSpeed);
                yield return null;
            }

            _adjustRotationCoroutine = null;
        }

        // PORTED_RVA: 0x4aa9594
        public override void OnWeaponActivate(bool active)
        {
            if (_isUi)
            {
                CachedGo.SetSafeActive(false);
                StopFollowing();
                return;
            }

            CachedGo.SetSafeActive(active);
            if (active)
            {
                if (!_isFollowing)
                {
                    StartFollowing();
                }
            }
            else
            {
                StopFollowing();
            }
        }

        // PORTED_RVA: 0x4aa90a0
        private static global::UnityEngine.Vector3 GetOscillation(global::UnityEngine.Vector3 amplitude, global::UnityEngine.Vector3 frequency, global::UnityEngine.Vector3 phase)
        {
            float time = global::UnityEngine.Time.timeSinceLevelLoad * 0.1f;
            float x = frequency.x != 0f ? amplitude.x * global::UnityEngine.Mathf.Sin(phase.x * global::UnityEngine.Mathf.PI + frequency.x * time) : 0f;
            float y = frequency.y != 0f ? amplitude.y * global::UnityEngine.Mathf.Sin(phase.y * global::UnityEngine.Mathf.PI + frequency.y * time) : 0f;
            float z = frequency.z != 0f ? amplitude.z * global::UnityEngine.Mathf.Sin(phase.z * global::UnityEngine.Mathf.PI + frequency.z * time) : 0f;
            return new global::UnityEngine.Vector3(x, y, z);
        }

        // PORTED_RVA: 0x4aa9604
        private void StartFollowing()
        {
            _isFollowing = true;
        }

        // PORTED_RVA: 0x4aa95fc
        private void StopFollowing()
        {
            _isFollowing = false;
        }

        // PORTED_RVA: 0x4aa9610
        protected override void OnDestroying()
        {
            StopFollowing();
            base.OnDestroying();
        }

        // PORTED_RVA: 0x4aa96b0
        private void StopAndDisposeSounds()
        {
            _droneStartSoundUnit?.Stop();
            _droneFlySoundUnit?.Stop();
            _droneStopSoundUnit?.Stop();
            _droneStartSoundUnit = null;
            _droneFlySoundUnit = null;
            _droneStopSoundUnit = null;
        }

        // PORTED_RVA: 0x4aa983c
        public override void Dispose()
        {
            StopAndDisposeSounds();
            _droneLifetimeController?.Deactivate();
            if (_characterController != null)
            {
                _characterController.StartPositionSet -= OnStartPositionSet;
            }
            _isFollowing = false;
            for (int i = 0; i < _propelersAnimations.Length; i++)
            {
                _propelersAnimations[i].StopAndReset();
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4aa9974
        public DroneEquipmentController()
        {
        }
    }
}
