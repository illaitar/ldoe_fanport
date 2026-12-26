// PORTED_CLASS: LdoeClient.Network.PeerConnectFail
namespace LdoeClient.Network
{
    public enum PeerConnectFail
    {
        None = -1,
        Canceled = 0,
        Closed = 1,
        ErrorReceived = 2,
        Timeout = 3,
        AlreadyConnected = 4,
        ProxiesExhausted = 5,
        NoHostProxies = 6,
        ProxyConfigLoadFail = 7,
        FailedWithException = 8,
        DnsResolveFail = 9,
    }
}
