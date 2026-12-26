// PORTED_CLASS: Assets.Core.Game.Battle.Target.AtvTurretTargetSelector
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class AtvTurretTargetSelector : global::Assets.Core.Game.Battle.Target.TargetSelectionController<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget, global::Assets.Core.Game.Battle.Target.AtvTurretTargetDetector>
    {
        // PORTED_RVA: 0x4a72c28
        protected override global::Assets.Core.Game.Battle.Target.ISelectionRankCalculator<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget> Calculator
        {
            get => new global::Assets.Core.Game.Battle.Target.SimpleDistanceRankCalculator<global::Assets.Core.Game.Battle.Target.AtvTurretWrappedTarget>();
        }

        // PORTED_RVA: 0x4a72c90
        public void Init(global::System.Collections.Generic.HashSet<string> filter)
        {
            foreach (string item in filter)
            {
                _detector.AddFilter(item);
            }
        }

        // PORTED_RVA: 0x4a72dcc
        public AtvTurretTargetSelector()
        {
        }
    }
}
