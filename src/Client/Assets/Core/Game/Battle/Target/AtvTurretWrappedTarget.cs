// PORTED_CLASS: Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class AtvTurretWrappedTarget : global::Assets.Core.Game.Battle.Target.TargetControllerToSimpleTargetControllerAdapter<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget>
    {
        // PORTED_RVA: 0x4a72e14
        public override global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget WrappedContext
        {
            get => this;
        }

        // PORTED_RVA: 0x4a72b40
        public AtvTurretWrappedTarget()
        {
        }
    }
}
