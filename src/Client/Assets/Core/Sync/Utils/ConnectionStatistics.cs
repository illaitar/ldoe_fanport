// DISABLED_SCOPE: Sync connection statistics (offline safe no-op, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Utils
{
    public class ConnectionStatistics
    {
        private readonly global::Assets.Core.Manager.AnalyticsManager _analyticsManager;
        private double _closeTs;
        private string _reason;
        private global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo _connectionInfo;

        public ConnectionStatistics(global::Assets.Core.Manager.AnalyticsManager analyticsManager)
        {
            _analyticsManager = analyticsManager;
        }

        public void Unpause(double time)
        {
        }

        public void NetworkClose(string reason)
        {
            _reason = reason;
            _closeTs = GetLocalTs();
        }

        public void NetworkConnecting()
        {
        }

        private double GetLocalTs()
        {
            return global::System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        }

        public void SetConnectionInfo(global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo connectionInfo)
        {
            _connectionInfo = connectionInfo;
        }
    }
}
