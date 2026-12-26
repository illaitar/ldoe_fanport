// PORTED_CLASS: Client.Auth.KefirId.Apple.AppleSignInCredential
namespace Client.Auth.KefirId.Apple
{
    // PORTED_RVA: 0x53c2b58
    // PORTED_RVA: 0x53c2c08
    // PORTED_RVA: 0x53c2cf0
    // PORTED_RVA: 0x53c2e48
    // PORTED_RVA: 0x53c2e84
    // PORTED_RVA: 0x53c2ea4
    // PORTED_RVA: 0x53c3010
    // PORTED_RVA: 0x53c3098
    // PORTED_RVA: 0x53c3214
    // PORTED_RVA: 0x53c326c
    public record AppleSignInCredential
    {
        // PORTED_RVA: 0x53c2bb8
        // PORTED_RVA: 0x53c2bc0
        public string IdToken { get; set; }

        // PORTED_RVA: 0x53c2bc8
        // PORTED_RVA: 0x53c2bd0
        public string GivenName { get; set; }

        // PORTED_RVA: 0x53c2bd8
        // PORTED_RVA: 0x53c2be0
        public string FamilyName { get; set; }

        // PORTED_RVA: 0x53c2be8
        // PORTED_RVA: 0x53c2bf0
        public string Nickname { get; set; }

        // PORTED_RVA: 0x53c2bf8
        // PORTED_RVA: 0x53c2c00
        public string Email { get; set; }

        // PORTED_RVA: 0x53c2ad8
        public AppleSignInCredential(string IdToken, string GivenName, string FamilyName, string Nickname, string Email)
        {
            this.IdToken = IdToken;
            this.GivenName = GivenName;
            this.FamilyName = FamilyName;
            this.Nickname = Nickname;
            this.Email = Email;
        }

        // PORTED_RVA: 0x53c32e4
        public void Deconstruct(out string IdToken, out string GivenName, out string FamilyName, out string Nickname, out string Email)
        {
            IdToken = this.IdToken;
            GivenName = this.GivenName;
            FamilyName = this.FamilyName;
            Nickname = this.Nickname;
            Email = this.Email;
        }
    }
}
