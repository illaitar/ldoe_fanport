// PORTED_CLASS: Client.Auth.KefirId.Contract.AppleSdkCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a4430
    // PORTED_RVA: 0x53a44a0
    // PORTED_RVA: 0x53a4588
    // PORTED_RVA: 0x53a4628
    // PORTED_RVA: 0x53a4664
    // PORTED_RVA: 0x53a4684
    // PORTED_RVA: 0x53a4700
    // PORTED_RVA: 0x53a4788
    // PORTED_RVA: 0x53a4794
    // PORTED_RVA: 0x53a482c
    // PORTED_RVA: 0x53a4884
    public record AppleSdkCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a4490
        // PORTED_RVA: 0x53a4498
        [JsonPropertyName("id_token")]
        [JsonRequired]
        public string IdToken { get; set; }

        // PORTED_RVA: 0x53a4410
        public AppleSdkCredentials(string IdToken)
        {
            this.IdToken = IdToken;
        }

        // PORTED_RVA: 0x53a48b8
        public void Deconstruct(out string IdToken)
        {
            IdToken = this.IdToken;
        }
    }
}
