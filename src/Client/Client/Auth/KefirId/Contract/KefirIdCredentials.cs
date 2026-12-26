// PORTED_CLASS: Client.Auth.KefirId.Contract.KefirIdCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a3eac
    // PORTED_RVA: 0x53a3f2c
    // PORTED_RVA: 0x53a4014
    // PORTED_RVA: 0x53a40c0
    // PORTED_RVA: 0x53a40fc
    // PORTED_RVA: 0x53a411c
    // PORTED_RVA: 0x53a4214
    // PORTED_RVA: 0x53a429c
    // PORTED_RVA: 0x53a43c0
    // PORTED_RVA: 0x53a4408
    public abstract record KefirIdCredentials
    {
        // PORTED_RVA: 0x53a3f0c
        // PORTED_RVA: 0x53a3f14
        [JsonPropertyName("flow")]
        public LoginFlow Flow { get; set; }

        // PORTED_RVA: 0x53a3f1c
        // PORTED_RVA: 0x53a3f24
        [JsonPropertyName("nickname")]
        public string Nickname { get; set; }
    }
}
