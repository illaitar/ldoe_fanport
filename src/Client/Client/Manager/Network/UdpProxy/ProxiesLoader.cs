// PORTED_CLASS: Client.Manager.Network.UdpProxy.ProxiesLoader
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Manager.Network.UdpProxy
{
    public class ProxiesLoader : IProxiesLoader
    {
        private readonly IHttpByteRequestLoader _requestLoader;
        private readonly IReadOnlyList<string> _proxyUrls;
        private Right<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>> _result;
        private IAwaiter<IEither<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>> _loadProxiesAwaiter;

        // PORTED_RVA: 0x4d90a98
        public ProxiesLoader(IHttpByteRequestLoader requestLoader, IReadOnlyList<string> proxyUrls)
        {
            _requestLoader = requestLoader;
            _proxyUrls = proxyUrls;
        }

        // PORTED_RVA: 0x4d90adc
        // PORTED_RVA: 0x4d91a20
        public async IAwaiter<IEither<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>> LoadProxies()
        {
            if (_result != null)
            {
                return _result;
            }

            if (_proxyUrls == null || _proxyUrls.Count <= 0)
            {
                return new Left<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>(UdpProxyFailReason.NoProxyUrls);
            }

            if (_loadProxiesAwaiter == null || _loadProxiesAwaiter.IsCompleted)
            {
                _loadProxiesAwaiter = InnerLoadProxies();
            }

            return await _loadProxiesAwaiter;
        }

        // PORTED_RVA: 0x4d90ba4
        // PORTED_RVA: 0x4d90dc4
        private async IAwaiter<IEither<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>> InnerLoadProxies()
        {
            foreach (string url in _proxyUrls)
            {
                IEither<string, byte[]> response = await _requestLoader.SendGetBytesRequest(5f, url);
                if (response.IsLeft)
                {
                    continue;
                }

                if (!TryDeserialize(response.AsRight, out Dictionary<string, string[]> deserialized))
                {
                    continue;
                }

                var proxies = new Dictionary<string, IReadOnlyList<IPAddress>>();
                foreach (var (host, ipStrings) in deserialized)
                {
                    if (string.IsNullOrEmpty(host) || ipStrings == null)
                    {
                        continue;
                    }

                    var addresses = new List<IPAddress>(ipStrings.Length);
                    for (int i = 0; i < ipStrings.Length; i++)
                    {
                        if (IPAddress.TryParse(ipStrings[i], out IPAddress address))
                        {
                            addresses.Add(address);
                        }
                    }

                    proxies[host] = addresses;
                }

                _result = new Right<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>(proxies);
                return _result;
            }

            return new Left<UdpProxyFailReason, Dictionary<string, IReadOnlyList<IPAddress>>>(UdpProxyFailReason.ProxyUrlsAttemptsExhausted);
        }

        // PORTED_RVA: 0x4d90c70
        private static bool TryDeserialize(byte[] byteResponse, out Dictionary<string, string[]> result)
        {
            try
            {
                result = JsonSerializer.Deserialize<Dictionary<string, string[]>>(byteResponse);
                return result != null;
            }
            catch
            {
                result = null;
                return false;
            }
        }
    }
}
