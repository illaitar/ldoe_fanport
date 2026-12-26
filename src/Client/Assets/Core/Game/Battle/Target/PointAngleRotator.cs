// PORTED_CLASS: Assets.Core.Game.Battle.Target.PointAngleRotator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class PointAngleRotator : global::Assets.Core.Game.Battle.Target.IAngleRotator
    {
        private global::UnityEngine.Vector3 _target;

        // PORTED_RVA: 0x4a74814
        public PointAngleRotator(global::UnityEngine.Vector3 target)
        {
            _target = target;
        }

        // PORTED_RVA: 0x4a74850
        public float UpdateAngle(global::UnityEngine.Vector3 position)
        {
            global::UnityEngine.Vector3 normalized = (position - _target).normalized;
            float angle = global::UnityEngine.Mathf.Atan2(normalized.x, normalized.z) * global::UnityEngine.Mathf.Rad2Deg;
            return normalized.x < 0f ? angle + 360f : angle;
        }

        // PORTED_RVA: 0x4a74940
        public float GetDistance(global::UnityEngine.Vector3 position)
        {
            return global::UnityEngine.Vector3.Distance(position, _target);
        }
    }
}
