// PORTED_CLASS: Client.Manager.Network.UdpProxy.UdpHostProxyModel
using System.Collections.Generic;
using System.Net;

namespace Client.Manager.Network.UdpProxy
{
    public class UdpHostProxyModel : IUdpHostProxyModel
    {
        private readonly List<IPAddress> _candidates;
        private readonly IProxyRandom _random;
        private int _remaining;

        // PORTED_RVA: 0x4d92574
        public int Count => _candidates.Count;

        // PORTED_RVA: 0x4d925bc
        public UdpHostProxyModel(IReadOnlyList<IPAddress> addresses, IProxyRandom random)
        {
            _candidates = new List<IPAddress>(addresses);
            _random = random;
            _remaining = _candidates.Count;
        }

        // PORTED_RVA: 0x4d92690
        public bool TryGetNext(out IPAddress address, out UdpProxyFailReason failReason)
        {
            if (_candidates.Count < 1)
            {
                address = null;
                failReason = UdpProxyFailReason.NoHostProxies;
                return false;
            }

            if (_remaining <= 0)
            {
                address = null;
                failReason = UdpProxyFailReason.HostProxiesAttemptsExhausted;
                return false;
            }

            int index = _random.Next(_remaining);
            address = _candidates[index];
            int lastIndex = _remaining - 1;
            (_candidates[index], _candidates[lastIndex]) = (_candidates[lastIndex], _candidates[index]);
            _remaining--;
            failReason = UdpProxyFailReason.None;
            return true;
        }

        // PORTED_RVA: 0x4d92890
        public void Reset()
        {
            _remaining = _candidates.Count;
        }
    }
}
