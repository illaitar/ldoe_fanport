// PORTED_CLASS: LdoeClient.Network.QualityUpdatedHandler
namespace LdoeClient.Network
{
    // PORTED_RVA: 0x893c118
    // PORTED_RVA: 0x893c1b8
    public delegate void QualityUpdatedHandler(int roundTripTime, float packetLoss, int mtu);
}
