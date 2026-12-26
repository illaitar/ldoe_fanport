namespace Client.Manager.GameLoader.GameLoadSteps
{
    public class CreateNetworkStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Manager.NetworkContext _networkContext;

        public override string StepId => "create_offline_network";
        public override string StepDescription => "Создаём серверных хостов: оффлайн или реальных";

        public CreateNetworkStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, global::Assets.Core.Manager.NetworkContext networkContext)
            : base(manager, context)
        {
            _networkContext = networkContext;
        }

        protected override void OnLoad()
        {
            CreateNetwork(_networkContext);
            CallCompleted();
        }

        private void CreateNetwork(global::Assets.Core.Manager.NetworkContext networkContext)
        {
            global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo connectionInfo = _context.ConnectionInfo;
            global::Framework.Legacy.Core.Now.RealNow realNow = new global::Framework.Legacy.Core.Now.RealNow();
            networkContext.Dns = new global::Assets.Core.Sync.Utils.UnityDns(connectionInfo.DnsResolveTimeout, realNow, _manager);
            networkContext.Host = CreateRealHost(connectionInfo, realNow);
            networkContext.RealNow = realNow;
            networkContext.ProxyModel = CreateRealProxy();
            networkContext.HttpTransport = CreateRealHttpTransport();
        }

        private global::Framework.Legacy.Udp.Host.IHost<global::Framework.Legacy.Udp.TransportPeer.ITransportPeer> CreateRealHost(
            global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo connectionInfo,
            global::Framework.Legacy.Core.Now.INow realNow)
        {
            global::Assets.Core.Manager.BtlConnectManager.ConnectionParams connectionParams = _context.ConnectionParams;
            if (connectionInfo.UseTcpInsteadUdp)
            {
                return new global::TcpSocketClient.TcpHost();
            }

            return new global::Framework.Legacy.Udp.Host.EnetHost(
                connectionParams.MaxConnections,
                connectionParams.UpdateTime,
                connectionParams.EnetMinTimeout,
                connectionParams.EnetMaxTimeout,
                100,
                connectionInfo.UdpChecksumEnabled,
                GetIsNetworkStatistic(),
                1000,
                realNow);
        }

        private global::Client.Manager.Network.UdpProxy.IUdpNetworkProxyModel CreateRealProxy()
        {
            global::Client.Manager.Network.UdpProxy.RequestManagerByteRequestLoader loader =
                new global::Client.Manager.Network.UdpProxy.RequestManagerByteRequestLoader(_manager.RequestManager);
            global::Client.Manager.Network.UdpProxy.ProxiesLoader proxiesLoader =
                new global::Client.Manager.Network.UdpProxy.ProxiesLoader(loader, _manager.ConnectionInfo.UdpProxyUrls);
            global::Client.Manager.Network.UdpProxy.UnityEngineProxyRandom random =
                new global::Client.Manager.Network.UdpProxy.UnityEngineProxyRandom();
            return new global::Client.Manager.Network.UdpProxy.UdpNetworkProxyModel(proxiesLoader, random);
        }

        private global::Framework.Http.HttpTransport.IHttpTransport CreateRealHttpTransport()
        {
            return new global::Framework.UnityHttp.HttpTransport.UnityHttpTransport(
                global::System.TimeSpan.FromSeconds(_manager.ConnectionInfo.HttpDefaultTimeoutSeconds));
        }

        private static bool GetIsNetworkStatistic()
        {
            return false;
        }
    }
}
