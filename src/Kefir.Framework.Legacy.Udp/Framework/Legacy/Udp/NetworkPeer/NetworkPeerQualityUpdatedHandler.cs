// PORTED_CLASS: Framework.Legacy.Udp.NetworkPeer.NetworkPeerQualityUpdatedHandler
namespace Framework.Legacy.Udp.NetworkPeer
{
    // PORTED_RVA: 0x890e510
    // PORTED_RVA: 0x890e61c
    public delegate void NetworkPeerQualityUpdatedHandler(global::Framework.Legacy.Udp.NetworkPeer.INetworkPeer peer, int roundTripTime, float packetLoss, int mtu);
}
