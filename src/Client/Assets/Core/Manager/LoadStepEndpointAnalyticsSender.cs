// PORTED_CLASS: Assets.Core.Manager.LoadStepEndpointAnalyticsSender
using UnityEngine.Networking;

namespace Assets.Core.Manager
{
    public class LoadStepEndpointAnalyticsSender : IEndpointAnalyticsSender
    {
        // LDOE_PATCH: strip remote Kefir analytics endpoint
        private const string _loadStepAnalyticsUrl = "";

        // PORTED_RVA: 0x5787c80
        public void SendEvent(byte[] eventToSend)
        {
            // DISABLED_SCOPE: skip remote load_steps analytics POST in offline mode (eliminates Curl error 6 spam)
            return;
        }

        // PORTED_RVA: 0x5787d9c
        public LoadStepEndpointAnalyticsSender()
        {
        }
    }
}
