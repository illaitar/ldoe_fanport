// PORTED_CLASS: Framework.Legacy.Udp.TransportPeer.TransportPeerQualityUpdatedHandler
namespace Framework.Legacy.Udp.TransportPeer
{
    // PORTED_RVA: 0x890a51c
    // PORTED_RVA: 0x890a628
    public delegate void TransportPeerQualityUpdatedHandler(global::Framework.Legacy.Udp.TransportPeer.ITransportPeer peer, int roundTripTime, float packetLoss, int mtu);
}
