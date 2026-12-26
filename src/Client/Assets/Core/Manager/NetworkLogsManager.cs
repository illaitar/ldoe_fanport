using System.Collections.Generic;
using System.Net;
using System.Text;
using Assets.Core.Manager.ConnectionInitializers;

namespace Assets.Core.Manager
{
    public class NetworkLogsManager
    {
        private readonly ConnectionInfo _connectionInfo;
        private readonly AnalyticsManager _analyticsManager;

        public NetworkLogsManager(ConnectionInfo connectionInfo, AnalyticsManager analyticsManager)
        {
            _connectionInfo = connectionInfo;
            _analyticsManager = analyticsManager;
        }

        public void Send(string category, string message)
        {
            if (!_connectionInfo.UseNetworkLogs)
            {
                return;
            }
            _analyticsManager.SendHttpTrack(category, message);
        }

        public void SendHostAddresses(string source, string hostname, IReadOnlyCollection<IPAddress> addresses)
        {
            if (!_connectionInfo.UseNetworkLogs)
            {
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.Append(hostname);
            sb.Append("_");
            foreach (IPAddress address in addresses)
            {
                sb.Append(address);
                sb.Append(':');
                sb.Append(address.AddressFamily.ToString());
                sb.Append(';');
            }
            _analyticsManager.SendHttpTrack("host_" + source, sb.ToString());
        }
    }
}
