// PORTED_CLASS: Assets.Core.Game.Battle.Target.LocationExitAngleRotator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class LocationExitAngleRotator : global::Assets.Core.Game.Battle.Target.IAngleRotator
    {
        private global::UnityEngine.Vector2 _size;

        // PORTED_RVA: 0x4a736bc
        public LocationExitAngleRotator(global::UnityEngine.Vector2 size)
        {
            _size = size;
        }

        // PORTED_RVA: 0x4a736e8
        public float UpdateAngle(global::UnityEngine.Vector3 position)
        {
            float xAngle = position.x < 0f ? -90f : 90f;
            float zAngle = position.z < 0f ? 180f : 0f;
            float xDist = _size.x + 0.5f - global::UnityEngine.Mathf.Abs(position.x);
            float zDist = _size.y + 0.5f - global::UnityEngine.Mathf.Abs(position.z);
            return zDist <= xDist ? zAngle : xAngle;
        }

        // PORTED_RVA: 0x4a73740
        public float GetDistance(global::UnityEngine.Vector3 position)
        {
            float xDist = _size.x + 0.5f - global::UnityEngine.Mathf.Abs(position.x);
            float zDist = _size.y + 0.5f - global::UnityEngine.Mathf.Abs(position.z);
            return zDist <= xDist ? zDist : xDist;
        }
    }
}
