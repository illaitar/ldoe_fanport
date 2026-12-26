// PORTED_CLASS: Client.Auth.KefirId.Contract.HuaweiSdkMigrationCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a7568
    // PORTED_RVA: 0x53a75e8
    // PORTED_RVA: 0x53a76d0
    // PORTED_RVA: 0x53a77ac
    // PORTED_RVA: 0x53a77e8
    // PORTED_RVA: 0x53a7808
    // PORTED_RVA: 0x53a78ac
    // PORTED_RVA: 0x53a7934
    // PORTED_RVA: 0x53a7940
    // PORTED_RVA: 0x53a79fc
    // PORTED_RVA: 0x53a7a54
    public record HuaweiSdkMigrationCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a75c8
        // PORTED_RVA: 0x53a75d0
        [JsonPropertyName("id_token")]
        [JsonRequired]
        public string IdToken { get; set; }

        // PORTED_RVA: 0x53a75d8
        // PORTED_RVA: 0x53a75e0
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("forward_token")]
        public string ForwardToken { get; set; }

        // PORTED_RVA: 0x53a752c
        public HuaweiSdkMigrationCredentials(string IdToken, string ForwardToken)
        {
            this.IdToken = IdToken;
            this.ForwardToken = ForwardToken;
        }

        // PORTED_RVA: 0x53a7a98
        public void Deconstruct(out string IdToken, out string ForwardToken)
        {
            IdToken = this.IdToken;
            ForwardToken = this.ForwardToken;
        }
    }
}
