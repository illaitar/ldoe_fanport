// PORTED_CLASS: Client.Manager.Network.UdpProxy.UnityEngineProxyRandom
using UnityEngine;

namespace Client.Manager.Network.UdpProxy
{
    public class UnityEngineProxyRandom : IProxyRandom
    {
        // PORTED_RVA: 0x4d9323c
        public int Next(int maxExclusive)
        {
            return Random.Range(0, maxExclusive);
        }

        // PORTED_RVA: 0x4d93248
        public UnityEngineProxyRandom()
        {
        }
    }
}
