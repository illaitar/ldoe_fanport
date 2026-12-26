// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicMotorcycleRendererController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public sealed class DynamicMotorcycleRendererController : global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleRendererController
    {
        // PORTED_RVA: 0x4a64ee4
        private void Update()
        {
            if (InitedController)
            {
                UpdateDirty();
            }
        }

        // PORTED_RVA: 0x4a64ef4
        public DynamicMotorcycleRendererController()
        {
        }
    }
}
