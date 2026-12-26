// PORTED_CLASS: Client.Auth.KefirId.Apple.AppleSignInFailure
namespace Client.Auth.KefirId.Apple
{
    // PORTED_RVA: 0x53c3388
    // PORTED_RVA: 0x53c3408
    // PORTED_RVA: 0x53c34f0
    // PORTED_RVA: 0x53c35d4
    // PORTED_RVA: 0x53c3610
    // PORTED_RVA: 0x53c3630
    // PORTED_RVA: 0x53c3728
    // PORTED_RVA: 0x53c37b0
    // PORTED_RVA: 0x53c38d4
    // PORTED_RVA: 0x53c392c
    public record AppleSignInFailure
    {
        // PORTED_RVA: 0x53c33e8
        // PORTED_RVA: 0x53c33f0
        public bool CancelledByPlayer { get; set; }

        // PORTED_RVA: 0x53c33f8
        // PORTED_RVA: 0x53c3400
        public string Message { get; set; }

        // PORTED_RVA: 0x53c3360
        public AppleSignInFailure(bool CancelledByPlayer, string Message)
        {
            this.CancelledByPlayer = CancelledByPlayer;
            this.Message = Message;
        }

        // PORTED_RVA: 0x53c396c
        public void Deconstruct(out bool CancelledByPlayer, out string Message)
        {
            CancelledByPlayer = this.CancelledByPlayer;
            Message = this.Message;
        }
    }
}
