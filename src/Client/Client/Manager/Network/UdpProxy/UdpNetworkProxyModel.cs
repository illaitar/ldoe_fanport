// PORTED_CLASS: Client.Manager.Network.UdpProxy.UdpNetworkProxyModel
using System.Collections.Generic;
using System.Net;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Manager.Network.UdpProxy
{
    public class UdpNetworkProxyModel : IUdpNetworkProxyModel
    {
        private readonly IProxiesLoader _proxiesLoader;
        private readonly IProxyRandom _proxyRandom;
        private readonly Dictionary<string, UdpHostProxyModel> _hostProxies;

        // PORTED_RVA: 0x4d928dc
        public UdpNetworkProxyModel(IProxiesLoader proxiesLoader, IProxyRandom proxyRandom)
        {
            _proxiesLoader = proxiesLoader;
            _proxyRandom = proxyRandom;
            _hostProxies = new Dictionary<string, UdpHostProxyModel>(2);
        }

        // PORTED_RVA: 0x4d92998
        // PORTED_RVA: 0x4d92a80
        public async IAwaiter<IEither<UdpProxyFailReason, UdpHostProxyModel>> TryLoadProxies(string host)
        {
            if (_hostProxies.TryGetValue(host, out UdpHostProxyModel hostProxy))
            {
                return new Right<UdpProxyFailReason, UdpHostProxyModel>(hostProxy);
            }

            IEither<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>> result = await _proxiesLoader.LoadProxies();
            if (result.IsLeft)
            {
                return new Left<UdpProxyFailReason, UdpHostProxyModel>(result.AsLeft);
            }

            if (_hostProxies.TryGetValue(host, out hostProxy))
            {
                return new Right<UdpProxyFailReason, UdpHostProxyModel>(hostProxy);
            }

            if (!result.AsRight.TryGetValue(host, out IReadOnlyList<IPAddress> addresses))
            {
                return new Left<UdpProxyFailReason, UdpHostProxyModel>(UdpProxyFailReason.NoHostProxies);
            }

            var model = new UdpHostProxyModel(addresses, _proxyRandom);
            _hostProxies[host] = model;
            return new Right<UdpProxyFailReason, UdpHostProxyModel>(model);
        }
    }
}
