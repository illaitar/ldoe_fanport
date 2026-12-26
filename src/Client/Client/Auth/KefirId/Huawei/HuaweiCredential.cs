// PORTED_CLASS: Client.Auth.KefirId.Huawei.HuaweiCredential
namespace Client.Auth.KefirId.Huawei
{
    // PORTED_RVA: 0x5398a34
    // PORTED_RVA: 0x5398ac4
    // PORTED_RVA: 0x5398bac
    // PORTED_RVA: 0x5398c94
    // PORTED_RVA: 0x5398cd0
    // PORTED_RVA: 0x5398cf0
    // PORTED_RVA: 0x5398e04
    // PORTED_RVA: 0x5398e8c
    // PORTED_RVA: 0x5398fc0
    // PORTED_RVA: 0x5399018
    public record HuaweiCredential
    {
        // PORTED_RVA: 0x5398a94
        // PORTED_RVA: 0x5398a9c
        public string IdToken { get; set; }

        // PORTED_RVA: 0x5398aa4
        // PORTED_RVA: 0x5398aac
        public string Nickname { get; set; }

        // PORTED_RVA: 0x5398ab4
        // PORTED_RVA: 0x5398abc
        public string UnionId { get; set; }

        // PORTED_RVA: 0x53989e4
        public HuaweiCredential(string IdToken, string Nickname, string UnionId)
        {
            this.IdToken = IdToken;
            this.Nickname = Nickname;
            this.UnionId = UnionId;
        }

        // PORTED_RVA: 0x5399070
        public void Deconstruct(out string IdToken, out string Nickname, out string UnionId)
        {
            IdToken = this.IdToken;
            Nickname = this.Nickname;
            UnionId = this.UnionId;
        }
    }
}
