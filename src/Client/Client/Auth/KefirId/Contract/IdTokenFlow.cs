// PORTED_CLASS: Client.Auth.KefirId.Contract.IdTokenFlow
using System.Text.Json.Serialization;

namespace Client.Auth.KefirId.Contract
{
    // PORTED_RVA: 0x53a34ac
    // PORTED_RVA: 0x53a351c
    // PORTED_RVA: 0x53a3604
    // PORTED_RVA: 0x53a367c
    // PORTED_RVA: 0x53a36b8
    // PORTED_RVA: 0x53a36d8
    // PORTED_RVA: 0x53a3794
    // PORTED_RVA: 0x53a381c
    // PORTED_RVA: 0x53a3908
    // PORTED_RVA: 0x53a3960
    public record IdTokenFlow
    {
        // PORTED_RVA: 0x53a350c
        // PORTED_RVA: 0x53a3514
        [JsonPropertyName("client_id")]
        [JsonRequired]
        public string ClientId { get; set; }

        // PORTED_RVA: 0x539345c
        public IdTokenFlow(string ClientId)
        {
            this.ClientId = ClientId;
        }

        // PORTED_RVA: 0x53a3998
        public void Deconstruct(out string ClientId)
        {
            ClientId = this.ClientId;
        }
    }
}
