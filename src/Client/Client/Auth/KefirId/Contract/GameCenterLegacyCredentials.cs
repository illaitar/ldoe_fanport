// PORTED_CLASS: Client.Auth.KefirId.Contract.GameCenterLegacyCredentials
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a6184
    // PORTED_RVA: 0x53a6204
    // PORTED_RVA: 0x53a62ec
    // PORTED_RVA: 0x53a63c8
    // PORTED_RVA: 0x53a6404
    // PORTED_RVA: 0x53a6424
    // PORTED_RVA: 0x53a64dc
    // PORTED_RVA: 0x53a6564
    // PORTED_RVA: 0x53a6570
    // PORTED_RVA: 0x53a6640
    // PORTED_RVA: 0x53a6698
    public record GameCenterLegacyCredentials : KefirIdCredentials
    {
        // PORTED_RVA: 0x53a61e4
        // PORTED_RVA: 0x53a61ec
        [JsonPropertyName("legacy")]
        [JsonRequired]
        public GameCenterLegacyPacket Legacy { get; set; }

        // PORTED_RVA: 0x53a61f4
        // PORTED_RVA: 0x53a61fc
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("team")]
        public GameCenterTeamPacket Team { get; set; }

        // PORTED_RVA: 0x53a1d08
        public GameCenterLegacyCredentials(GameCenterLegacyPacket Legacy, GameCenterTeamPacket Team)
        {
            this.Legacy = Legacy;
            this.Team = Team;
        }

        // PORTED_RVA: 0x53a66dc
        public void Deconstruct(out GameCenterLegacyPacket Legacy, out GameCenterTeamPacket Team)
        {
            Legacy = this.Legacy;
            Team = this.Team;
        }
    }
}
