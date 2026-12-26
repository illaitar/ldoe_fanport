using UnityEngine;

namespace Client.Game.Battle.Location.Generation.LyingObjects.Destruction
{
    public class DebugTransportDestructionController : TransportDestructionControllerBase
    {
        private Vector3 _lastCollisionPoint;
        private Vector3 _lastForward;
        private bool _hasData;

        protected override void InnerDestroyObject(Vector3 originPosition, Vector3 originVelocity, Vector3 direction, float mass, Vector3 impactPoint)
        {
            _lastCollisionPoint = impactPoint;
            _lastForward = direction;
            _hasData = true;
        }

        private void OnDrawGizmos()
        {
            if (_hasData)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(_lastCollisionPoint, 0.2f);
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(_lastCollisionPoint, _lastCollisionPoint + _lastForward.normalized * 2f);
            }
        }

        public DebugTransportDestructionController()
        {
        }
    }
}
