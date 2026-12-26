namespace Assets.Core.Manager.BtlConnectManager
{
    public class ConnectionParams
    {
        public int MaxConnections { get; }
        public int EnetMinTimeout { get; } = 100;
        public int EnetMaxTimeout { get; } = 5000;
        public int UdpReconnectCount { get; } = 6;
        public int UdpAuthTryCount { get; } = 6;
        public int UdpReauthDelay { get; } = 2000;
        public int HttpDefaultTimeout { get; } = 10000;
        public int HttpMaxCount { get; } = 3;
        public int UpdateTime { get; } = 10;

        public ConnectionParams(int maxConnections)
        {
            MaxConnections = maxConnections;
        }
    }
}
