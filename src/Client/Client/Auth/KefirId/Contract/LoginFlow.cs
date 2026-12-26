// PORTED_CLASS: Client.Auth.KefirId.Contract.LoginFlow
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a39ac
    // PORTED_RVA: 0x53a3a1c
    // PORTED_RVA: 0x53a3b04
    // PORTED_RVA: 0x53a3b7c
    // PORTED_RVA: 0x53a3bb8
    // PORTED_RVA: 0x53a3bd8
    // PORTED_RVA: 0x53a3c94
    // PORTED_RVA: 0x53a3d1c
    // PORTED_RVA: 0x53a3e08
    // PORTED_RVA: 0x53a3e60
    public record LoginFlow
    {
        // PORTED_RVA: 0x53a3a0c
        // PORTED_RVA: 0x53a3a14
        [JsonPropertyName("IdToken")]
        [JsonRequired]
        public IdTokenFlow IdToken { get; set; }

        // PORTED_RVA: 0x539347c
        public LoginFlow(IdTokenFlow IdToken)
        {
            this.IdToken = IdToken;
        }

        // PORTED_RVA: 0x53a3e98
        public void Deconstruct(out IdTokenFlow IdToken)
        {
            IdToken = this.IdToken;
        }
    }
}
