// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderHatchController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderHatchController : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer Container;
        public global::UnityEngine.Transform Transform;
        [global::UnityEngine.SerializeField]
        private global::Unity.AI.Navigation.NavMeshLink _doorPassLink;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Vector3 OpenedFrontRotation;
        public global::UnityEngine.Vector3 OpenedBackRotation;
        public global::UnityEngine.Vector3 ClosedRotation;
        public float Speed;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private bool Locked = true;
        private static readonly global::System.Predicate<global::UnityEngine.Collider> DestroyedColliderPredicate = collider => collider == null;
        private bool _charactersNearHatch;
        private bool _playerNear;
        private readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Collider> _openersInside = new global::System.Collections.Generic.HashSet<global::UnityEngine.Collider>();
        private global::UnityEngine.Transform _lastOpenerTransform;
        private global::UnityEngine.Transform _playerTransform;
        private global::UnityEngine.Vector3 _rotation;
        private global::UnityEngine.Coroutine _animation;
        private bool _openedState;
        private global::UnityEngine.Vector3 _openedRotation;
        private bool _isBroken;

        // PORTED_RVA: 0x4c16284
        private float Delta => global::UnityEngine.Time.deltaTime * 60f;

        // PORTED_RVA: 0x4c162a4
        public void Start()
        {
            ChangeLocked();
        }

        // PORTED_RVA: 0x4c140b4
        public void SetLocked(bool value)
        {
            Locked = value;
            ChangeLocked();
        }

        // PORTED_RVA: 0x4c16554
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorOpenerMarker>() != null)
            {
                _openersInside.Add(other);
                _lastOpenerTransform = other.transform;
                RefreshNearHatchState();
                return;
            }

            global::Assets.Core.Game.Battle.Target.DoorTriggerController trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (trigger == null || !CheckToReact(trigger))
            {
                return;
            }

            _playerTransform = other.transform;
            _playerNear = true;
            RefreshNearHatchState();
        }

        // PORTED_RVA: 0x4c1683c
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorOpenerMarker>() != null)
            {
                if (!_openersInside.Remove(other))
                {
                    return;
                }

                RefreshNearHatchState();
                return;
            }

            global::Assets.Core.Game.Battle.Target.DoorTriggerController trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (trigger == null || !CheckToReact(trigger))
            {
                return;
            }

            _playerNear = false;
            _playerTransform = null;
            RefreshNearHatchState();
        }

        // PORTED_RVA: 0x4c166f4
        private void RefreshNearHatchState()
        {
            _openersInside.RemoveWhere(DestroyedColliderPredicate);
            _charactersNearHatch = _playerNear || _openersInside.Count > 0;
            CharactersNearHatchChanged();
        }

        // PORTED_RVA: 0x4c169b0
        private void CharactersNearHatchChanged()
        {
            StartPlayAnimation();
            ChangeLocked();
        }

        // PORTED_RVA: 0x4c167bc
        private static bool CheckToReact(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
            return controller.ControllerTag == "player" && !controller.CharacterController.IsDead && controller.CharacterController.IsHomeBuilder;
        }

        // PORTED_RVA: 0x4c162a8
        private void ChangeLocked()
        {
            if (_isBroken)
            {
                Container.HatchCollider.enabled = false;
                Container.HatchObstacle.enabled = false;
                Container.AttackCollider.enabled = false;
            }
            else if (Locked)
            {
                Container.HatchCollider.enabled = true;
                Container.HatchObstacle.enabled = true;
                Container.AttackCollider.enabled = true;
            }
            else
            {
                bool closed = !_openedState;
                Container.HatchCollider.enabled = closed;
                Container.HatchObstacle.enabled = closed;
                Container.AttackCollider.enabled = closed;
                for (int i = 0; i < Container.Obstacles.Count; i++)
                {
                    Container.Obstacles[i].enabled = closed;
                }
            }

            if (_doorPassLink != null)
            {
                _doorPassLink.enabled = !Locked;
            }
        }

        // PORTED_RVA: 0x4c169c8
        private void StartPlayAnimation()
        {
            bool prevOpenedState = _openedState;
            global::UnityEngine.Vector3 targetRotation = ClosedRotation;
            if (!Locked && _charactersNearHatch)
            {
                if (!prevOpenedState)
                {
                    _openedRotation = OpenedFrontRotation;
                    if (TryGetOpenerPosition(out global::UnityEngine.Vector3 openerPosition))
                    {
                        _openedRotation = global::UnityEngine.Vector3.Angle(Transform.forward, Transform.position - openerPosition) < 90f
                            ? OpenedFrontRotation
                            : OpenedBackRotation;
                    }

                    _openedState = true;
                }

                targetRotation = _openedRotation;
            }
            else
            {
                _openedState = false;
            }

            if (_animation != null)
            {
                StopCoroutine(_animation);
                _animation = null;
            }

            _animation = StartCoroutine(Animation(targetRotation));
            if (_openedState != prevOpenedState)
            {
                global::Assets.Core.Manager.GameManager.Instance.SoundManager.PlaySound(_openedState ? "sounds_builder_door_open" : "sounds_builder_door_close");
            }
        }

        // PORTED_RVA: 0x4c16df4
        private global::System.Collections.IEnumerator Animation(global::UnityEngine.Vector3 targetRotation)
        {
            while (true)
            {
                _rotation = global::UnityEngine.Vector3.MoveTowards(_rotation, targetRotation, Speed * Delta);
                Container.HatchTransform.localRotation = global::UnityEngine.Quaternion.Euler(_rotation);
                if ((_rotation - targetRotation).sqrMagnitude < 0.01f)
                {
                    yield break;
                }

                yield return null;
            }
        }

        // PORTED_RVA: 0x4c16cf4
        private bool TryGetOpenerPosition(out global::UnityEngine.Vector3 position)
        {
            if (_playerNear && _playerTransform != null)
            {
                position = _playerTransform.position;
                return true;
            }

            if (_openersInside.Count > 0 && _lastOpenerTransform != null)
            {
                position = _lastOpenerTransform.position;
                return true;
            }

            position = global::UnityEngine.Vector3.zero;
            return false;
        }

        // PORTED_RVA: 0x4c16eac
        public void Break()
        {
            _isBroken = true;
            ChangeLocked();
        }

        // PORTED_RVA: 0x4c16eb8
        public BuilderHatchController()
        {
        }
    }
}
