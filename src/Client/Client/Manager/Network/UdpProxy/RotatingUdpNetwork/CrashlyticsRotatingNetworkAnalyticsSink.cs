// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.CrashlyticsRotatingNetworkAnalyticsSink
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Manager;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork
{
    public class CrashlyticsRotatingNetworkAnalyticsSink : IRotatingNetworkAnalyticsSink
    {
        private readonly Dictionary<string, int> _sentByPrefix = new Dictionary<string, int>();
        private readonly Dictionary<string, int> _suppressedByPrefix = new Dictionary<string, int>();

        // PORTED_RVA: 0x4d93f60
        public void Report(string prefix, string message, int sessionLimit)
        {
            try
            {
                _sentByPrefix.TryGetValue(prefix, out int count);
                if (count < sessionLimit)
                {
                    _sentByPrefix[prefix] = count + 1;
                    string stackTrace = new StackTrace().ToString();
                    CrashlyticsManager.LogException(new FirstCustomException(prefix, message, stackTrace));
                }
                else
                {
                    Suppress(prefix);
                }
            }
            catch (Exception)
            {
            }
        }

        // PORTED_RVA: 0x4d94178
        private void Suppress(string prefix)
        {
            _suppressedByPrefix.TryGetValue(prefix, out int count);
            count++;
            _suppressedByPrefix[prefix] = count;
            CrashlyticsManager.SetKey(CustomKey(prefix), count.ToString());
        }

        // PORTED_RVA: 0x4d9426c
        private static string CustomKey(string prefix)
        {
            return prefix.Trim('[', ']') + "_suppressed";
        }

        // PORTED_RVA: 0x4d94314
        public CrashlyticsRotatingNetworkAnalyticsSink()
        {
        }
    }
}
