// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderBikeGarageGatewayController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderBikeGarageGatewayController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator GatewayAnimator;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.BoxCollider GatewayCollider;
        public global::UnityEngine.Collider GatewayAttackCollider;
        public global::UnityEngine.AI.NavMeshObstacle GatewayObstacle;
        [global::UnityEngine.SpaceAttribute]
        public string OpenSound = "sounds_garage_door_open";
        public string CloseSound = "sounds_garage_door_open";
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _startPointForBikeCheck;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _endPointForBikeCheck;
        [global::UnityEngine.SerializeField]
        private global::Unity.AI.Navigation.NavMeshLink _gatewayLink;
        private bool _openedState;
        private static readonly int OpenAnimatorKey = global::UnityEngine.Animator.StringToHash("Open");
        private static readonly int CloseAnimatorKey = global::UnityEngine.Animator.StringToHash("Close");
        private static readonly global::UnityEngine.WaitForSeconds WaitEndAnimation = new global::UnityEngine.WaitForSeconds(0.7f);
        private global::UnityEngine.Coroutine _gateAnimation;
        private bool _hasObstacle;
        private static readonly global::System.Predicate<global::UnityEngine.Collider> DestroyedColliderPredicate = collider => collider == null;
        private int _charactersNearHatch;
        private readonly global::System.Collections.Generic.HashSet<global::UnityEngine.Collider> _insideColliders = new global::System.Collections.Generic.HashSet<global::UnityEngine.Collider>();

        // PORTED_RVA: 0x4bf15fc
        public void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            if (other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorOpenerMarker>() == null)
            {
                global::Assets.Core.Game.Battle.Target.DoorTriggerController trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
                if (trigger == null || trigger.ControllerTag != "player" || trigger.CharacterController.IsDead)
                {
                    return;
                }
            }

            _insideColliders.Add(other);
            RefreshInsideCount();
        }

        // PORTED_RVA: 0x4bf1804
        public void OnTriggerExit(global::UnityEngine.Collider other)
        {
            if (other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorOpenerMarker>() != null)
            {
                if (!_insideColliders.Remove(other))
                {
                    return;
                }

                DetectObstacle();
                RefreshInsideCount();
                return;
            }

            global::Assets.Core.Game.Battle.Target.DoorTriggerController trigger = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (trigger == null || trigger.ControllerTag != "player" || trigger.CharacterController.IsDead)
            {
                return;
            }

            DetectObstacle();
            _insideColliders.Remove(other);
            RefreshInsideCount();
        }

        // PORTED_RVA: 0x4bf1760
        private void RefreshInsideCount()
        {
            _insideColliders.RemoveWhere(DestroyedColliderPredicate);
            _charactersNearHatch = _insideColliders.Count;
        }

        // PORTED_RVA: 0x4bf199c
        private void DetectObstacle()
        {
            global::UnityEngine.Vector3 start = _startPointForBikeCheck.position;
            global::UnityEngine.Vector3 end = _endPointForBikeCheck.position;
            global::UnityEngine.Vector3 diff = end - start;
            global::UnityEngine.Vector3 dir = diff.normalized;
            float dist = diff.magnitude;
            _hasObstacle = global::UnityEngine.Physics.Raycast(start, dir, out global::UnityEngine.RaycastHit _, dist, global::UnityEngine.LayerMask.GetMask("Obstacle"));
        }

        // PORTED_RVA: 0x4bf1bdc
        private void OnEnable()
        {
            ResetState();
            EnableColliders(true);
        }

        // PORTED_RVA: 0x4bf1d44
        private void OnDisable()
        {
            ResetState();
        }

        // PORTED_RVA: 0x4bf1d48
        public void Update()
        {
            bool shouldOpen = _charactersNearHatch > 0 || _hasObstacle;
            if (_gateAnimation != null || _openedState == shouldOpen)
            {
                return;
            }

            _openedState = shouldOpen;
            _gateAnimation = StartCoroutine(UpdateColliders());
            GatewayAnimator.SetTrigger(shouldOpen ? OpenAnimatorKey : CloseAnimatorKey);
            global::Assets.Core.Manager.GameManager.Instance.SoundManager.PlaySound(shouldOpen ? OpenSound : CloseSound, transform);
        }

        // PORTED_RVA: 0x4bf1ec8
        private global::System.Collections.IEnumerator UpdateColliders()
        {
            if (_openedState)
            {
                yield return WaitEndAnimation;
                EnableColliders(false);
            }
            else
            {
                EnableColliders(true);
                yield return WaitEndAnimation;
            }

            _gateAnimation = null;
        }

        // PORTED_RVA: 0x4bf1c7c
        private void EnableColliders(bool open)
        {
            GatewayCollider.enabled = open;
            GatewayObstacle.enabled = open;
            GatewayAttackCollider.enabled = open;
            if (_gatewayLink != null)
            {
                _gatewayLink.enabled = open;
            }
        }

        // PORTED_RVA: 0x4bf1bf8
        private void ResetState()
        {
            if (_gateAnimation != null)
            {
                StopCoroutine(_gateAnimation);
                _gateAnimation = null;
            }

            if (_insideColliders != null)
            {
                _insideColliders.Clear();
            }

            _charactersNearHatch = 0;
            _openedState = false;
            _hasObstacle = false;
        }

        // PORTED_RVA: 0x4bf1f5c
        private void OnDestroy()
        {
            StopAllCoroutines();
            ResetState();
        }

        // PORTED_RVA: 0x4bf1f78
        public BuilderBikeGarageGatewayController()
        {
        }
    }
}
