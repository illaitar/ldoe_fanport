// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetAngleRotator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class TargetAngleRotator : global::Assets.Core.Game.Battle.Target.IAngleRotator
    {
        private global::UnityEngine.Transform _target;

        // PORTED_RVA: 0x4a749d4
        public TargetAngleRotator(global::UnityEngine.Transform target)
        {
            _target = target;
        }

        // PORTED_RVA: 0x4a74a04
        public float UpdateAngle(global::UnityEngine.Vector3 position)
        {
            global::UnityEngine.Vector3 normalized = (_target.position - position).normalized;
            float angle = global::UnityEngine.Mathf.Atan2(normalized.x, normalized.z) * global::UnityEngine.Mathf.Rad2Deg;
            return normalized.x < 0f ? angle + 360f : angle;
        }

        // PORTED_RVA: 0x4a74b0c
        public float GetDistance(global::UnityEngine.Vector3 position)
        {
            return global::UnityEngine.Vector3.Distance(_target.position, position);
        }
    }
}
