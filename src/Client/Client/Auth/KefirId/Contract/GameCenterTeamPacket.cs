// PORTED_CLASS: Client.Auth.KefirId.Contract.GameCenterTeamPacket
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a5954
    // PORTED_RVA: 0x53a5a04
    // PORTED_RVA: 0x53a5aec
    // PORTED_RVA: 0x53a5c5c
    // PORTED_RVA: 0x53a5c98
    // PORTED_RVA: 0x53a5cb8
    // PORTED_RVA: 0x53a5e38
    // PORTED_RVA: 0x53a5ec0
    // PORTED_RVA: 0x53a6050
    // PORTED_RVA: 0x53a60a8
    public record GameCenterTeamPacket
    {
        // PORTED_RVA: 0x53a59b4
        // PORTED_RVA: 0x53a59bc
        [JsonPropertyName("uid")]
        [JsonRequired]
        public string TeamPlayerId { get; set; }

        // PORTED_RVA: 0x53a59c4
        // PORTED_RVA: 0x53a59cc
        [JsonPropertyName("signature")]
        [JsonRequired]
        public string Signature { get; set; }

        // PORTED_RVA: 0x53a59d4
        // PORTED_RVA: 0x53a59dc
        [JsonPropertyName("salt")]
        [JsonRequired]
        public string Salt { get; set; }

        // PORTED_RVA: 0x53a59e4
        // PORTED_RVA: 0x53a59ec
        [JsonPropertyName("timestamp")]
        [JsonRequired]
        public long Timestamp { get; set; }

        // PORTED_RVA: 0x53a59f4
        // PORTED_RVA: 0x53a59fc
        [JsonPropertyName("public_key_url")]
        [JsonRequired]
        public string PublicKeyUrl { get; set; }

        // PORTED_RVA: 0x53a2408
        public GameCenterTeamPacket(string TeamPlayerId, string Signature, string Salt, long Timestamp, string PublicKeyUrl)
        {
            this.TeamPlayerId = TeamPlayerId;
            this.Signature = Signature;
            this.Salt = Salt;
            this.Timestamp = Timestamp;
            this.PublicKeyUrl = PublicKeyUrl;
        }

        // PORTED_RVA: 0x53a6114
        public void Deconstruct(out string TeamPlayerId, out string Signature, out string Salt, out long Timestamp, out string PublicKeyUrl)
        {
            TeamPlayerId = this.TeamPlayerId;
            Signature = this.Signature;
            Salt = this.Salt;
            Timestamp = this.Timestamp;
            PublicKeyUrl = this.PublicKeyUrl;
        }
    }
}
