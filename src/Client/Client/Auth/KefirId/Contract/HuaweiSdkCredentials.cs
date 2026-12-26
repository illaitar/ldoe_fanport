// PORTED_CLASS: Client.Auth.KefirId.Contract.HuaweiSdkCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a7090
    // PORTED_RVA: 0x53a7100
    // PORTED_RVA: 0x53a71e8
    // PORTED_RVA: 0x53a7288
    // PORTED_RVA: 0x53a72c4
    // PORTED_RVA: 0x53a72e4
    // PORTED_RVA: 0x53a7360
    // PORTED_RVA: 0x53a73e8
    // PORTED_RVA: 0x53a73f4
    // PORTED_RVA: 0x53a748c
    // PORTED_RVA: 0x53a74e4
    public record HuaweiSdkCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a70f0
        // PORTED_RVA: 0x53a70f8
        [JsonPropertyName("id_token")]
        [JsonRequired]
        public string IdToken { get; set; }

        // PORTED_RVA: 0x53a7070
        public HuaweiSdkCredentials(string IdToken)
        {
            this.IdToken = IdToken;
        }

        // PORTED_RVA: 0x53a7518
        public void Deconstruct(out string IdToken)
        {
            IdToken = this.IdToken;
        }
    }
}
