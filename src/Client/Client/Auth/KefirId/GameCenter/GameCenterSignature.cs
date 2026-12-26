// PORTED_CLASS: Client.Auth.KefirId.GameCenter.GameCenterSignature
namespace Client.Auth.KefirId.GameCenter
{
    // PORTED_RVA: 0x53a2d34
    // PORTED_RVA: 0x53a2dd4
    // PORTED_RVA: 0x53a2ebc
    // PORTED_RVA: 0x53a2ff8
    // PORTED_RVA: 0x53a3034
    // PORTED_RVA: 0x53a3054
    // PORTED_RVA: 0x53a31a4
    // PORTED_RVA: 0x53a322c
    // PORTED_RVA: 0x53a3398
    // PORTED_RVA: 0x53a33f0
    public record GameCenterSignature
    {
        // PORTED_RVA: 0x53a2d94
        // PORTED_RVA: 0x53a2d9c
        public string Signature { get; set; }

        // PORTED_RVA: 0x53a2da4
        // PORTED_RVA: 0x53a2dac
        public string Salt { get; set; }

        // PORTED_RVA: 0x53a2db4
        // PORTED_RVA: 0x53a2dbc
        public long Timestamp { get; set; }

        // PORTED_RVA: 0x53a2dc4
        // PORTED_RVA: 0x53a2dcc
        public string PublicKeyUrl { get; set; }

        // PORTED_RVA: 0x53a2cd4
        public GameCenterSignature(string Signature, string Salt, long Timestamp, string PublicKeyUrl)
        {
            this.Signature = Signature;
            this.Salt = Salt;
            this.Timestamp = Timestamp;
            this.PublicKeyUrl = PublicKeyUrl;
        }

        // PORTED_RVA: 0x53a344c
        public void Deconstruct(out string Signature, out string Salt, out long Timestamp, out string PublicKeyUrl)
        {
            Signature = this.Signature;
            Salt = this.Salt;
            Timestamp = this.Timestamp;
            PublicKeyUrl = this.PublicKeyUrl;
        }
    }
}
