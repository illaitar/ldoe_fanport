// PORTED_CLASS: Client.Manager.Network.UdpProxy.RotatingUdpNetwork.RotatingNetworkAnalyticsObserver
using System.Collections.Generic;
using System.Net;

namespace Client.Manager.Network.UdpProxy.RotatingUdpNetwork
{
    public class RotatingNetworkAnalyticsObserver : IRotatingNetworkObserver
    {
        private const string ProxyUsedPrefix = "[rotating_network_proxy_used]";
        private const string AllFailedPrefix = "[rotating_network_all_failed]";
        private const string None = "none";
        private const int ProxyUsedSessionLimit = 3;
        private const int AllFailedSessionLimit = 3;

        private readonly IRotatingNetworkAnalyticsSink _sink;
        private readonly List<string> _triedProxies = new List<string>();
        private RotatingNetworkState _previousState = RotatingNetworkState.None;
        private bool _episodeInProgress;
        private string _primaryIp;
        private string _primaryFail;

        // PORTED_RVA: 0x4d93250
        public RotatingNetworkAnalyticsObserver(IRotatingNetworkAnalyticsSink sink)
        {
            _sink = sink;
        }

        // PORTED_RVA: 0x4d932f4
        public void OnStateEntered(RotatingNetworkState state, RotatingNetworkContext context)
        {
            switch (state)
            {
                case RotatingNetworkState.ResolveDns:
                    StartEpisode();
                    break;
                case RotatingNetworkState.Connecting:
                    OnConnecting(context);
                    break;
                case RotatingNetworkState.LoadProxies:
                    OnLoadProxies(context);
                    break;
                case RotatingNetworkState.Authorized:
                    OnAuthorized(context);
                    break;
                case RotatingNetworkState.TerminalClosed:
                    OnTerminalClosed(context);
                    break;
            }

            _previousState = state;
        }

        // PORTED_RVA: 0x4d9338c
        private void StartEpisode()
        {
            _episodeInProgress = true;
            _triedProxies.Clear();
            _primaryIp = null;
            _primaryFail = null;
        }

        // PORTED_RVA: 0x4d93418
        private void OnConnecting(RotatingNetworkContext context)
        {
            if (_previousState == RotatingNetworkState.SetNextProxy)
            {
                _triedProxies.Add(Format(context.IPAddress));
            }
            else
            {
                _primaryIp = Format(context.IPAddress);
            }
        }

        // PORTED_RVA: 0x4d934f4
        private void OnLoadProxies(RotatingNetworkContext context)
        {
            if (_primaryFail != null)
            {
                return;
            }

            _primaryFail = FormatFail(context);
        }

        // PORTED_RVA: 0x4d93528
        private void OnAuthorized(RotatingNetworkContext context)
        {
            if (!_episodeInProgress)
            {
                return;
            }

            _episodeInProgress = false;
            if (_triedProxies.Count == 0)
            {
                return;
            }

            string usedProxy = _triedProxies[_triedProxies.Count - 1];
            int proxiesTotal = context.HostProxies != null ? context.HostProxies.Count : 0;
            string message =
                $"{ProxyUsedPrefix} peer={context.PeerId}, host={context.Hostname}, primary_ip={_primaryIp ?? None}, primary_fail={_primaryFail ?? None}, " +
                $"used_proxy={usedProxy}, proxy_attempts={_triedProxies.Count}, " +
                $"failed_proxies=[{FormatFailedProxies()}], proxies_total={proxiesTotal}";
            _sink.Report(ProxyUsedPrefix, message, ProxyUsedSessionLimit);
        }

        // PORTED_RVA: 0x4d9392c
        private void OnTerminalClosed(RotatingNetworkContext context)
        {
            if (_previousState == RotatingNetworkState.Authorized || !_episodeInProgress)
            {
                return;
            }

            _episodeInProgress = false;
            if (_primaryFail == null)
            {
                _primaryFail = FormatFail(context);
            }

            int proxiesTotal = context.HostProxies != null ? context.HostProxies.Count : 0;
            string message =
                $"{AllFailedPrefix} peer={context.PeerId}, host={context.Hostname}, primary_ip={_primaryIp ?? None}, primary_fail={_primaryFail}, " +
                $"proxy_attempts={_triedProxies.Count}, tried_proxies=[{string.Join(",", _triedProxies)}], " +
                $"terminal_fail={FormatFail(context)}, proxies_total={proxiesTotal}";
            _sink.Report(AllFailedPrefix, message, AllFailedSessionLimit);
        }

        // PORTED_RVA: 0x4d93eac
        private string FormatFailedProxies()
        {
            int count = _triedProxies.Count - 1;
            if (count <= 0)
            {
                return string.Empty;
            }

            return string.Join(",", _triedProxies.GetRange(0, count));
        }

        // PORTED_RVA: 0x4d93da8
        private static string FormatFail(RotatingNetworkContext context)
        {
            var connectFailReason = context.ConnectFailReason;
            if (!connectFailReason.HasValue)
            {
                return None;
            }

            return $"{connectFailReason.Value.Item1}/{connectFailReason.Value.Item2}";
        }

        // PORTED_RVA: 0x4d93d48
        private static string Format(IPAddress ipAddress)
        {
            return ipAddress != null ? ipAddress.ToString() : None;
        }
    }
}
