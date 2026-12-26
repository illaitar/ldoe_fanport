// PORTED_CLASS: Assets.Core.Manager.TechnicalAnalyticsTracks.VoidTechnicalTracksSender
namespace Assets.Core.Manager.TechnicalAnalyticsTracks
{
    public class VoidTechnicalTracksSender : global::Assets.Core.Manager.TechnicalAnalyticsTracks.ITechnicalTracksSender
    {
        private readonly global::System.Collections.Generic.Dictionary<string, object> _trackParams;

        // PORTED_RVA: 0x57d4cfc
        public global::System.Collections.Generic.Dictionary<string, object> BuildTrackParams(string action, string label, string subLabel = "", double value = 1d)
        {
            return _trackParams;
        }

        // PORTED_RVA: 0x57d4d04
        public void SendTrack(string category, global::System.Collections.Generic.Dictionary<string, object> trackParams)
        {
        }

        // PORTED_RVA: 0x57d4c74
        public VoidTechnicalTracksSender()
        {
            _trackParams = new global::System.Collections.Generic.Dictionary<string, object>();
        }
    }
}
