using System.Collections;
using System.Linq;
using UnityEngine;

namespace Client.Game.Battle.Location.Generation.LyingObjects.Destruction
{
    public class TransportDestructionController : TransportDestructionControllerBase
    {
        [SerializeField]
        private float _disableDelay = 2f;
        [SerializeField]
        private Rigidbody[] _rigidbodies;
        [SerializeField]
        private Collider[] _decorPhysicsColliders;
        [SerializeField]
        private ForceApplyMode _forceApplyMode;
        [SerializeField]
        private ForceMode _forceMode = ForceMode.Impulse;
        [SerializeField]
        private Transform _alignPoint;
        [SerializeField]
        private float _forceMultiplier = 1f;
        [SerializeField]
        [Range(0f, 1f)]
        private float _directionAdjustment = 0.5f;

        public void ApplyExternalForce(Vector3 direction, Vector3 position)
        {
            InnerDestroyObject(Vector3.zero, Vector3.one.normalized, direction, 1f, position);
        }

        protected override void InnerDestroyObject(Vector3 originPosition, Vector3 originVelocity, Vector3 direction, float mass, Vector3 impactPoint)
        {
            foreach (Collider collider in _collidersForCollision)
            {
                collider.gameObject.SetActive(false);
            }
            float finalImpactForce = originVelocity.magnitude * mass * _forceMultiplier;
            switch (_forceApplyMode)
            {
                case ForceApplyMode.AlignedToVector:
                    ApplyAlignedToVectorForce(direction, finalImpactForce);
                    break;
                case ForceApplyMode.AlongDirection:
                    ApplyAlongDirectionForce(direction, impactPoint, finalImpactForce);
                    break;
                case ForceApplyMode.FromImpactPoint:
                    ApplyFromImpactPointForce(impactPoint, finalImpactForce);
                    break;
                case ForceApplyMode.DirectionAdjustment:
                    ApplyAlongDirectionForce(Vector3.Lerp(direction, _alignPoint.forward, _directionAdjustment), impactPoint, finalImpactForce);
                    break;
            }
        }

        private void ApplyAlignedToVectorForce(Vector3 transportForward, float finalImpactForce)
        {
            if (_alignPoint == null)
            {
                return;
            }
            Vector3 forward = _alignPoint.forward;
            Vector3 dir = Vector3.Dot(transportForward, forward) >= 0f ? forward : -forward;
            ApplyForce(dir * finalImpactForce, _alignPoint.position);
        }

        private void ApplyAlongDirectionForce(Vector3 transportForward, Vector3 collisionPoint, float finalImpactForce)
        {
            ApplyForce(transportForward.normalized * finalImpactForce, collisionPoint);
        }

        private void ApplyFromImpactPointForce(Vector3 collisionPoint, float finalImpactForce)
        {
            ApplyForce(Vector3.zero, collisionPoint, finalImpactForce, true);
        }

        private void ApplyForce(Vector3 forceVector, Vector3 position, float force = 0f, bool isDestructible = false)
        {
            foreach (Rigidbody rb in _rigidbodies)
            {
                rb.isKinematic = false;
                if (isDestructible)
                {
                    forceVector = (rb.worldCenterOfMass - position).normalized * force;
                }
                rb.AddForceAtPosition(forceVector, position, _forceMode);
            }
            StartCoroutine(DisablePhysics(_disableDelay));
        }

        private IEnumerator DisablePhysics(float delay)
        {
            yield return new WaitForSeconds(delay);
            foreach (Rigidbody rb in _rigidbodies)
            {
                if (rb != null)
                {
                    rb.isKinematic = true;
                }
            }
            foreach (Collider collider in _decorPhysicsColliders)
            {
                collider.enabled = false;
            }
        }

        private void Reset()
        {
            _rigidbodies = GetComponentsInChildren<Rigidbody>();
            int decorPhysicsLayer = LayerMask.NameToLayer("DecorPhysics");
            _decorPhysicsColliders = GetComponentsInChildren<Collider>(true).Where(innerCollider => innerCollider.gameObject.layer == decorPhysicsLayer).ToArray();
        }

        public TransportDestructionController()
        {
        }
    }
}
