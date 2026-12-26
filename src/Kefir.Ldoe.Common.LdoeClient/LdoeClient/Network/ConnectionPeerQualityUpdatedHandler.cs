// PORTED_CLASS: LdoeClient.Network.ConnectionPeerQualityUpdatedHandler
namespace LdoeClient.Network
{
    // PORTED_RVA: 0x893b314
    // PORTED_RVA: 0x893b420
    public delegate void ConnectionPeerQualityUpdatedHandler(global::LdoeClient.Network.IConnectionPeer peer, int roundTripTime, float packetLoss, int mtu);
}
