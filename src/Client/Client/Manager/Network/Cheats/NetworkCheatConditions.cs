// PORTED_CLASS: Client.Manager.Network.Cheats.NetworkCheatConditions
using LdoeClient.Network;

namespace Client.Manager.Network.Cheats
{
    // PORTED_RVA: 0x4d9a0c8
    // PORTED_RVA: 0x4d9a148
    // PORTED_RVA: 0x4d9a230
    // PORTED_RVA: 0x4d9a338
    // PORTED_RVA: 0x4d9a374
    // PORTED_RVA: 0x4d9a394
    // PORTED_RVA: 0x4d9a48c
    // PORTED_RVA: 0x4d9a514
    // PORTED_RVA: 0x4d9a638
    // PORTED_RVA: 0x4d9a690
    // PORTED_RVA: 0x4d9a6c4
    public record NetworkCheatConditions
    {
        // PORTED_RVA: 0x4d9a128
        // PORTED_RVA: 0x4d9a130
        public int ConnectFailuresToInject { get; set; }

        // PORTED_RVA: 0x4d9a138
        // PORTED_RVA: 0x4d9a140
        public PeerConnectFail ConnectFailReason { get; set; } = PeerConnectFail.Closed;
    }
}
