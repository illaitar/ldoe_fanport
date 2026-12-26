// PORTED_CLASS: Assets.Core.Game.Battle.Target.HarpoonSelectionRankCalculator`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class HarpoonSelectionRankCalculator<TTarget> : global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<TTarget> where TTarget : class, global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>
    {
        private const float ProximityFactor = 0.125f;

        // PORTED_RVA: 0x6c0e7cc
        public float Calculate(TTarget target, global::UnityEngine.Transform self)
        {
            global::UnityEngine.Vector3 toTarget = target.Transform.position - self.position;
            return CalculateDirectionMultiplier(toTarget, self) * CalculateProximity(toTarget.sqrMagnitude);
        }

        // PORTED_RVA: 0x6c0e8f8
        private float CalculateProximity(float distance)
        {
            return global::UnityEngine.Mathf.Exp(distance * -ProximityFactor + 2f) + 1f;
        }

        // PORTED_RVA: 0x6c0e920
        private float CalculateDirectionMultiplier(global::UnityEngine.Vector3 toTarget, global::UnityEngine.Transform self)
        {
            float num = (global::UnityEngine.Vector3.Dot(toTarget.normalized, self.forward) + 1f) * 0.5f;
            return num * num;
        }

        // PORTED_RVA: 0x6c0ea38
        public HarpoonSelectionRankCalculator()
        {
        }
    }
}
