// PORTED_CLASS: Assets.Core.Game.Battle.Target.SimpleDistanceRankCalculator`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    internal class SimpleDistanceRankCalculator<TTarget> : global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<TTarget> where TTarget : global::Assets.Core.Game.Battle.Target.ISimpleTargetController<TTarget>
    {
        private const float SqrRadius = 100f;
        private const float InvertedSqrRadius = 0.01f;

        // PORTED_RVA: 0x7a989fc
        public float Calculate(TTarget target, global::UnityEngine.Transform self)
        {
            return global::UnityEngine.Mathf.Clamp01((SqrRadius - (target.Transform.position - self.position).sqrMagnitude) * InvertedSqrRadius);
        }

        // PORTED_RVA: 0x7a98b28
        public SimpleDistanceRankCalculator()
        {
        }
    }
}
