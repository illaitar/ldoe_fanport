// PORTED_CLASS: Client.Auth.KefirId.Contract.GoogleSdkCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a6738
    // PORTED_RVA: 0x53a67a8
    // PORTED_RVA: 0x53a6890
    // PORTED_RVA: 0x53a6930
    // PORTED_RVA: 0x53a696c
    // PORTED_RVA: 0x53a698c
    // PORTED_RVA: 0x53a6a08
    // PORTED_RVA: 0x53a6a90
    // PORTED_RVA: 0x53a6a9c
    // PORTED_RVA: 0x53a6b34
    // PORTED_RVA: 0x53a6b8c
    public record GoogleSdkCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a6798
        // PORTED_RVA: 0x53a67a0
        [JsonPropertyName("id_token")]
        [JsonRequired]
        public string IdToken { get; set; }

        // PORTED_RVA: 0x53a6718
        public GoogleSdkCredentials(string IdToken)
        {
            this.IdToken = IdToken;
        }

        // PORTED_RVA: 0x53a6bc0
        public void Deconstruct(out string IdToken)
        {
            IdToken = this.IdToken;
        }
    }
}
