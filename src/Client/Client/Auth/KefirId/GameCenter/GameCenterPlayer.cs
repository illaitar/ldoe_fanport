// PORTED_CLASS: Client.Auth.KefirId.GameCenter.GameCenterPlayer
namespace Client.Auth.KefirId.GameCenter
{
    // PORTED_RVA: 0x53a2534
    // PORTED_RVA: 0x53a25d4
    // PORTED_RVA: 0x53a26bc
    // PORTED_RVA: 0x53a2810
    // PORTED_RVA: 0x53a284c
    // PORTED_RVA: 0x53a286c
    // PORTED_RVA: 0x53a29bc
    // PORTED_RVA: 0x53a2a44
    // PORTED_RVA: 0x53a2bb0
    // PORTED_RVA: 0x53a2c08
    public record GameCenterPlayer
    {
        // PORTED_RVA: 0x53a2594
        // PORTED_RVA: 0x53a259c
        public string PlayerId { get; set; }

        // PORTED_RVA: 0x53a25a4
        // PORTED_RVA: 0x53a25ac
        public string TeamPlayerId { get; set; }

        // PORTED_RVA: 0x53a25b4
        // PORTED_RVA: 0x53a25bc
        public string DisplayName { get; set; }

        // PORTED_RVA: 0x53a25c4
        // PORTED_RVA: 0x53a25cc
        public bool ScopedIdsArePersistent { get; set; }

        // PORTED_RVA: 0x53a24d4
        public GameCenterPlayer(string PlayerId, string TeamPlayerId, string DisplayName, bool ScopedIdsArePersistent)
        {
            this.PlayerId = PlayerId;
            this.TeamPlayerId = TeamPlayerId;
            this.DisplayName = DisplayName;
            this.ScopedIdsArePersistent = ScopedIdsArePersistent;
        }

        // PORTED_RVA: 0x53a2c6c
        public void Deconstruct(out string PlayerId, out string TeamPlayerId, out string DisplayName, out bool ScopedIdsArePersistent)
        {
            PlayerId = this.PlayerId;
            TeamPlayerId = this.TeamPlayerId;
            DisplayName = this.DisplayName;
            ScopedIdsArePersistent = this.ScopedIdsArePersistent;
        }
    }
}
