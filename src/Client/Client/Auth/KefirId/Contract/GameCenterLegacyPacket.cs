// PORTED_CLASS: Client.Auth.KefirId.Contract.GameCenterLegacyPacket
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a5124
    // PORTED_RVA: 0x53a51d4
    // PORTED_RVA: 0x53a52bc
    // PORTED_RVA: 0x53a542c
    // PORTED_RVA: 0x53a5468
    // PORTED_RVA: 0x53a5488
    // PORTED_RVA: 0x53a5608
    // PORTED_RVA: 0x53a5690
    // PORTED_RVA: 0x53a5820
    // PORTED_RVA: 0x53a5878
    public record GameCenterLegacyPacket
    {
        // PORTED_RVA: 0x53a5184
        // PORTED_RVA: 0x53a518c
        [JsonPropertyName("uid")]
        [JsonRequired]
        public string PlayerId { get; set; }

        // PORTED_RVA: 0x53a5194
        // PORTED_RVA: 0x53a519c
        [JsonPropertyName("signature")]
        [JsonRequired]
        public string Signature { get; set; }

        // PORTED_RVA: 0x53a51a4
        // PORTED_RVA: 0x53a51ac
        [JsonPropertyName("salt")]
        [JsonRequired]
        public string Salt { get; set; }

        // PORTED_RVA: 0x53a51b4
        // PORTED_RVA: 0x53a51bc
        [JsonPropertyName("timestamp")]
        [JsonRequired]
        public long Timestamp { get; set; }

        // PORTED_RVA: 0x53a51c4
        // PORTED_RVA: 0x53a51cc
        [JsonPropertyName("public_key_url")]
        [JsonRequired]
        public string PublicKeyUrl { get; set; }

        // PORTED_RVA: 0x53a02dc
        public GameCenterLegacyPacket(string PlayerId, string Signature, string Salt, long Timestamp, string PublicKeyUrl)
        {
            this.PlayerId = PlayerId;
            this.Signature = Signature;
            this.Salt = Salt;
            this.Timestamp = Timestamp;
            this.PublicKeyUrl = PublicKeyUrl;
        }

        // PORTED_RVA: 0x53a58e4
        public void Deconstruct(out string PlayerId, out string Signature, out string Salt, out long Timestamp, out string PublicKeyUrl)
        {
            PlayerId = this.PlayerId;
            Signature = this.Signature;
            Salt = this.Salt;
            Timestamp = this.Timestamp;
            PublicKeyUrl = this.PublicKeyUrl;
        }
    }
}
