// PORTED_CLASS: Client.Auth.KefirId.Browser.KefirIdBrowserSettings
using System;

namespace Client.Auth.KefirId.Browser
{
    // PORTED_RVA: 0x53be8c0
    // PORTED_RVA: 0x53c0768
    // PORTED_RVA: 0x53c0828
    // PORTED_RVA: 0x53c0904
    // PORTED_RVA: 0x53c0ae8
    // PORTED_RVA: 0x53c0b1c
    // PORTED_RVA: 0x53c0b34
    // PORTED_RVA: 0x53c0cd0
    // PORTED_RVA: 0x53c0e6c
    // PORTED_RVA: 0x53c0ed0
    public sealed record KefirIdBrowserSettings
    {
        private const string ProviderPlaceholder = "{provider}";

        // PORTED_RVA: 0x53c07c8
        // PORTED_RVA: 0x53c07d0
        public string UrlTemplate { get; set; }

        // PORTED_RVA: 0x53c07d8
        // PORTED_RVA: 0x53c07e0
        public string ClientId { get; set; }

        // PORTED_RVA: 0x53c07e8
        // PORTED_RVA: 0x53c07f0
        public string RedirectUri { get; set; }

        // PORTED_RVA: 0x53c07f8
        // PORTED_RVA: 0x53c0800
        public string Scope { get; set; }

        // PORTED_RVA: 0x53c0808
        // PORTED_RVA: 0x53c0810
        public TimeSpan StateLifetime { get; set; }

        // PORTED_RVA: 0x53c0818
        // PORTED_RVA: 0x53c0820
        public TimeSpan ReturnGrace { get; set; }

        // PORTED_RVA: 0x53c06e8
        public KefirIdBrowserSettings(
            string UrlTemplate,
            string ClientId,
            string RedirectUri,
            string Scope,
            TimeSpan StateLifetime,
            TimeSpan ReturnGrace)
        {
            this.UrlTemplate = UrlTemplate;
            this.ClientId = ClientId;
            this.RedirectUri = RedirectUri;
            this.Scope = Scope;
            this.StateLifetime = StateLifetime;
            this.ReturnGrace = ReturnGrace;
        }

        // PORTED_RVA: 0x53be918
        public KefirIdBrowserSettings ForProvider(string slug)
        {
            return this with { UrlTemplate = UrlTemplate?.Replace(ProviderPlaceholder, slug) };
        }

        // PORTED_RVA: 0x53c0f4c
        public void Deconstruct(
            out string UrlTemplate,
            out string ClientId,
            out string RedirectUri,
            out string Scope,
            out TimeSpan StateLifetime,
            out TimeSpan ReturnGrace)
        {
            UrlTemplate = this.UrlTemplate;
            ClientId = this.ClientId;
            RedirectUri = this.RedirectUri;
            Scope = this.Scope;
            StateLifetime = this.StateLifetime;
            ReturnGrace = this.ReturnGrace;
        }
    }
}
