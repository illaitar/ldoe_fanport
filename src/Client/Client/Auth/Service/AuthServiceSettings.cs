// PORTED_CLASS: Client.Auth.Service.AuthServiceSettings
using System.Collections.Generic;

namespace Client.Auth.Service
{
    // PORTED_RVA: 0x537f900
    // PORTED_RVA: 0x537f970
    // PORTED_RVA: 0x537fa4c
    // PORTED_RVA: 0x537fac4
    // PORTED_RVA: 0x537faf8
    // PORTED_RVA: 0x537fb10
    // PORTED_RVA: 0x537fbe4
    // PORTED_RVA: 0x537fc94
    // PORTED_RVA: 0x537fcf8
    // PORTED_RVA: 0x537fd50
    public sealed record AuthServiceSettings
    {
        // PORTED_RVA: 0x537f960
        // PORTED_RVA: 0x537f968
        public IReadOnlyList<string> Urls { get; set; }

        // PORTED_RVA: 0x537f8e0
        public AuthServiceSettings(IReadOnlyList<string> Urls)
        {
            this.Urls = Urls;
        }

        // PORTED_RVA: 0x537fd88
        public void Deconstruct(out IReadOnlyList<string> Urls)
        {
            Urls = this.Urls;
        }
    }
}
