// PORTED_CLASS: Assets.Core.Game.Battle.Target.TargetHit
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public readonly struct TargetHit
    {
        public readonly global::Assets.Core.Game.Battle.Target.IEnemyTargetController Target;
        public readonly float Distance;

        // PORTED_RVA: 0x4a7376c
        public TargetHit(global::Assets.Core.Game.Battle.Target.IEnemyTargetController target, float distance)
        {
            Target = target;
            Distance = distance;
        }
    }
}
