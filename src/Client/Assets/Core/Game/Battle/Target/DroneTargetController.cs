// PORTED_CLASS: Assets.Core.Game.Battle.Target.DroneTargetController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Target
{
    public class DroneTargetController : global::Assets.Core.Game.Battle.Target.TargetController
    {
        // PORTED_RVA: 0x4a72f80
        public void UpdateMarkerState(int state)
        {
            ((global::Assets.Core.Game.Battle.Target.DroneTargetContainer)Container).AvailableState.State = state;
        }

        // PORTED_RVA: 0x4a73014
        public DroneTargetController()
        {
        }
    }
}
