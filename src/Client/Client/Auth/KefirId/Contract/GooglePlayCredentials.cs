// PORTED_CLASS: Client.Auth.KefirId.Contract.GooglePlayCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a6bd4
    // PORTED_RVA: 0x53a6c44
    // PORTED_RVA: 0x53a6d2c
    // PORTED_RVA: 0x53a6dcc
    // PORTED_RVA: 0x53a6e08
    // PORTED_RVA: 0x53a6e28
    // PORTED_RVA: 0x53a6ea4
    // PORTED_RVA: 0x53a6f2c
    // PORTED_RVA: 0x53a6f38
    // PORTED_RVA: 0x53a6fd0
    // PORTED_RVA: 0x53a7028
    public record GooglePlayCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a6c34
        // PORTED_RVA: 0x53a6c3c
        [JsonPropertyName("access_token")]
        [JsonRequired]
        public string AccessToken { get; set; }

        // PORTED_RVA: 0x539ebe4
        public GooglePlayCredentials(string AccessToken)
        {
            this.AccessToken = AccessToken;
        }

        // PORTED_RVA: 0x53a705c
        public void Deconstruct(out string AccessToken)
        {
            AccessToken = this.AccessToken;
        }
    }
}
