// PORTED_CLASS: Client.Auth.Credentials.LegacyCredentials
namespace Client.Auth.Credentials
{
    // PORTED_RVA: 0x53c4094
    // PORTED_RVA: 0x53c4114
    // PORTED_RVA: 0x53c41fc
    // PORTED_RVA: 0x53c42a8
    // PORTED_RVA: 0x53c42e4
    // PORTED_RVA: 0x53c4304
    // PORTED_RVA: 0x53c43e8
    // PORTED_RVA: 0x53c4470
    // PORTED_RVA: 0x53c4580
    // PORTED_RVA: 0x53c45d8
    public record LegacyCredentials
    {
        // PORTED_RVA: 0x53c40f4
        // PORTED_RVA: 0x53c40fc
        public string Uid { get; set; }

        // PORTED_RVA: 0x53c4104
        // PORTED_RVA: 0x53c410c
        public string Auth { get; set; }

        // PORTED_RVA: 0x53c4058
        public LegacyCredentials(string Uid, string Auth)
        {
            this.Uid = Uid;
            this.Auth = Auth;
        }

        // PORTED_RVA: 0x53c4620
        public void Deconstruct(out string Uid, out string Auth)
        {
            Uid = this.Uid;
            Auth = this.Auth;
        }
    }
}
