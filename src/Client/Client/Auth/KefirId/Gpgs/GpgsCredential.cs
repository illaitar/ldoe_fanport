// PORTED_CLASS: Client.Auth.KefirId.Gpgs.GpgsCredential
namespace Client.Auth.KefirId.Gpgs
{
    // PORTED_RVA: 0x539dc34
    // PORTED_RVA: 0x539dcb4
    // PORTED_RVA: 0x539dd9c
    // PORTED_RVA: 0x539de48
    // PORTED_RVA: 0x539de84
    // PORTED_RVA: 0x539dea4
    // PORTED_RVA: 0x539df88
    // PORTED_RVA: 0x539e010
    // PORTED_RVA: 0x539e120
    // PORTED_RVA: 0x539e178
    public record GpgsCredential
    {
        // PORTED_RVA: 0x539dc94
        // PORTED_RVA: 0x539dc9c
        public string AuthCode { get; set; }

        // PORTED_RVA: 0x539dca4
        // PORTED_RVA: 0x539dcac
        public string Nickname { get; set; }

        // PORTED_RVA: 0x539d8b4
        public GpgsCredential(string AuthCode, string Nickname)
        {
            this.AuthCode = AuthCode;
            this.Nickname = Nickname;
        }

        // PORTED_RVA: 0x539e1c0
        public void Deconstruct(out string AuthCode, out string Nickname)
        {
            AuthCode = this.AuthCode;
            Nickname = this.Nickname;
        }
    }
}
