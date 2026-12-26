// PORTED_CLASS: Assets.Core.Manager.TechnicalAnalyticsTracks.TechnicalTracksSenderFactory
namespace Assets.Core.Manager.TechnicalAnalyticsTracks
{
    public static class TechnicalTracksSenderFactory
    {
        // PORTED_RVA: 0x57d4c24
        public static global::Assets.Core.Manager.TechnicalAnalyticsTracks.ITechnicalTracksSender Build()
        {
            return new global::Assets.Core.Manager.TechnicalAnalyticsTracks.VoidTechnicalTracksSender();
        }
    }
}
