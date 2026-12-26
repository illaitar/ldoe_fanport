using System.Collections.Generic;
using UnityEngine;

namespace Client.Game.Battle.Location.Generation.LyingObjects.Destruction
{
    public abstract class TransportDestructionControllerBase : MonoBehaviour
    {
        [SerializeField]
        protected List<Collider> _collidersForCollision;

        public void DestroyObject(DestructionData data)
        {
            Vector3 impactPoint = default(Vector3);
            float minSqrDist = float.PositiveInfinity;
            bool found = false;
            foreach (Collider first in _collidersForCollision)
            {
                if (first == null)
                {
                    continue;
                }
                foreach (Collider second in data.Colliders)
                {
                    if (second == null)
                    {
                        continue;
                    }
                    (Vector3 point, float sqrDist) = CalcApproximateImpactPoint(first, second);
                    if (sqrDist < minSqrDist)
                    {
                        minSqrDist = sqrDist;
                        impactPoint = point;
                        found = true;
                    }
                }
            }
            if (found)
            {
                InnerDestroyObject(data.Position, data.Velocity, data.Forward, data.Mass, impactPoint);
            }
        }

        private (Vector3, float) CalcApproximateImpactPoint(Collider firstCollider, Collider secondCollider)
        {
            Vector3 firstPoint = firstCollider.ClosestPoint(GetColliderCenter(secondCollider));
            Vector3 secondPoint = secondCollider.ClosestPoint(GetColliderCenter(firstCollider));
            Vector3 mid = (firstPoint + secondPoint) * 0.5f;
            float sqrDist = (firstPoint - secondPoint).sqrMagnitude;
            return (mid, sqrDist);
        }

        private Vector3 GetColliderCenter(Collider collider)
        {
            if (collider is BoxCollider box)
            {
                return box.transform.TransformPoint(box.center);
            }
            if (collider is SphereCollider sphere)
            {
                return sphere.transform.TransformPoint(sphere.center);
            }
            if (collider is CapsuleCollider capsule)
            {
                return capsule.transform.TransformPoint(capsule.center);
            }
            return collider.bounds.center;
        }

        protected abstract void InnerDestroyObject(Vector3 originPosition, Vector3 originVelocity, Vector3 direction, float mass, Vector3 impactPoint);

        protected TransportDestructionControllerBase()
        {
        }
    }
}
