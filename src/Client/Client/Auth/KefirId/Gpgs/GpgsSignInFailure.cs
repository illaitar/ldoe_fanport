// PORTED_CLASS: Client.Auth.KefirId.Gpgs.GpgsSignInFailure
namespace Client.Auth.KefirId.Gpgs
{
    // PORTED_RVA: 0x539ec5c
    // PORTED_RVA: 0x539eccc
    // PORTED_RVA: 0x539edb4
    // PORTED_RVA: 0x539ee2c
    // PORTED_RVA: 0x539ee68
    // PORTED_RVA: 0x539ee88
    // PORTED_RVA: 0x539ef44
    // PORTED_RVA: 0x539efcc
    // PORTED_RVA: 0x539f0b8
    // PORTED_RVA: 0x539f110
    public record GpgsSignInFailure
    {
        // PORTED_RVA: 0x539ecbc
        // PORTED_RVA: 0x539ecc4
        public string Message { get; set; }

        // PORTED_RVA: 0x539d968
        public GpgsSignInFailure(string Message)
        {
            this.Message = Message;
        }

        // PORTED_RVA: 0x539f148
        public void Deconstruct(out string Message)
        {
            Message = this.Message;
        }
    }
}
