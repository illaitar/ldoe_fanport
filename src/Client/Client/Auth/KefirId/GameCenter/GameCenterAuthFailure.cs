// PORTED_CLASS: Client.Auth.KefirId.GameCenter.GameCenterAuthFailure
namespace Client.Auth.KefirId.GameCenter
{
    // PORTED_RVA: 0x539f184
    // PORTED_RVA: 0x539f204
    // PORTED_RVA: 0x539f2ec
    // PORTED_RVA: 0x539f3d0
    // PORTED_RVA: 0x539f40c
    // PORTED_RVA: 0x539f42c
    // PORTED_RVA: 0x539f524
    // PORTED_RVA: 0x539f5ac
    // PORTED_RVA: 0x539f6d0
    // PORTED_RVA: 0x539f728
    public record GameCenterAuthFailure
    {
        // PORTED_RVA: 0x539f1e4
        // PORTED_RVA: 0x539f1ec
        public bool CancelledByPlayer { get; set; }

        // PORTED_RVA: 0x539f1f4
        // PORTED_RVA: 0x539f1fc
        public string Message { get; set; }

        // PORTED_RVA: 0x539f15c
        public GameCenterAuthFailure(bool CancelledByPlayer, string Message)
        {
            this.CancelledByPlayer = CancelledByPlayer;
            this.Message = Message;
        }

        // PORTED_RVA: 0x539f768
        public void Deconstruct(out bool CancelledByPlayer, out string Message)
        {
            CancelledByPlayer = this.CancelledByPlayer;
            Message = this.Message;
        }
    }
}
