// PORTED_CLASS: Client.Auth.KefirId.Contract.GameCenterCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a4940
    // PORTED_RVA: 0x53a49f0
    // PORTED_RVA: 0x53a4ad8
    // PORTED_RVA: 0x53a4c78
    // PORTED_RVA: 0x53a4cb4
    // PORTED_RVA: 0x53a4cd4
    // PORTED_RVA: 0x53a4e14
    // PORTED_RVA: 0x53a4e9c
    // PORTED_RVA: 0x53a4ea8
    // PORTED_RVA: 0x53a4fe4
    // PORTED_RVA: 0x53a503c
    public record GameCenterCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a49a0
        // PORTED_RVA: 0x53a49a8
        [JsonPropertyName("uid")]
        [JsonRequired]
        public string Uid { get; set; }

        // PORTED_RVA: 0x53a49b0
        // PORTED_RVA: 0x53a49b8
        [JsonPropertyName("public_key_url")]
        [JsonRequired]
        public string PublicKeyUrl { get; set; }

        // PORTED_RVA: 0x53a49c0
        // PORTED_RVA: 0x53a49c8
        [JsonPropertyName("salt")]
        [JsonRequired]
        public string Salt { get; set; }

        // PORTED_RVA: 0x53a49d0
        // PORTED_RVA: 0x53a49d8
        [JsonPropertyName("signature")]
        [JsonRequired]
        public string Signature { get; set; }

        // PORTED_RVA: 0x53a49e0
        // PORTED_RVA: 0x53a49e8
        [JsonPropertyName("timestamp")]
        [JsonRequired]
        public long Timestamp { get; set; }

        // PORTED_RVA: 0x53a48cc
        public GameCenterCredentials(string Uid, string PublicKeyUrl, string Salt, string Signature, long Timestamp)
        {
            this.Uid = Uid;
            this.PublicKeyUrl = PublicKeyUrl;
            this.Salt = Salt;
            this.Signature = Signature;
            this.Timestamp = Timestamp;
        }

        // PORTED_RVA: 0x53a50ac
        public void Deconstruct(out string Uid, out string PublicKeyUrl, out string Salt, out string Signature, out long Timestamp)
        {
            Uid = this.Uid;
            PublicKeyUrl = this.PublicKeyUrl;
            Salt = this.Salt;
            Signature = this.Signature;
            Timestamp = this.Timestamp;
        }
    }
}
