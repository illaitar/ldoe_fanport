// PORTED_CLASS: Client.Auth.Service.TokenAcquired
namespace Client.Auth.Service
{
    // PORTED_RVA: 0x537df60
    // PORTED_RVA: 0x537df78
    // PORTED_RVA: 0x538ce88
    // PORTED_RVA: 0x538cf28
    // PORTED_RVA: 0x538d004
    // PORTED_RVA: 0x538d1a8
    // PORTED_RVA: 0x538d1dc
    // PORTED_RVA: 0x538d344
    // PORTED_RVA: 0x538d49c
    // PORTED_RVA: 0x538d500
    public sealed record TokenAcquired
    {
        // PORTED_RVA: 0x538cee8
        // PORTED_RVA: 0x538cef0
        public string Token { get; set; }

        // PORTED_RVA: 0x538cef8
        // PORTED_RVA: 0x538cf00
        public TokenSource Source { get; set; }

        // PORTED_RVA: 0x538cf08
        // PORTED_RVA: 0x538cf10
        public bool NewAccount { get; set; }

        // PORTED_RVA: 0x538cf18
        // PORTED_RVA: 0x538cf20
        public bool Stored { get; set; }

        // PORTED_RVA: 0x5381a34
        public TokenAcquired(string Token, TokenSource Source, bool NewAccount, bool Stored)
        {
            this.Token = Token;
            this.Source = Source;
            this.NewAccount = NewAccount;
            this.Stored = Stored;
        }

        // PORTED_RVA: 0x538d54c
        public void Deconstruct(out string Token, out TokenSource Source, out bool NewAccount, out bool Stored)
        {
            Token = this.Token;
            Source = this.Source;
            NewAccount = this.NewAccount;
            Stored = this.Stored;
        }
    }
}
