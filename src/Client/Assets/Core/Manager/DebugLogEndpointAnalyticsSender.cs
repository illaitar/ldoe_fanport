// PORTED_CLASS: Assets.Core.Manager.DebugLogEndpointAnalyticsSender
using System;
using System.Text;

namespace Assets.Core.Manager
{
    public class DebugLogEndpointAnalyticsSender : IEndpointAnalyticsSender
    {
        // PORTED_RVA: 0x5786264
        public void SendEvent(byte[] eventToSend)
        {
            int length = Array.IndexOf<byte>(eventToSend, 0);
            if (length < 0)
            {
                length = eventToSend.Length;
            }

            Encoding.UTF8.GetString(eventToSend.AsSpan(0, length));
        }

        // PORTED_RVA: 0x5786374
        public DebugLogEndpointAnalyticsSender()
        {
        }
    }
}
