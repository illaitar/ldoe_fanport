// PORTED_CLASS: Client.Auth.KefirId.KefirIdProviderInfo
namespace Client.Auth.KefirId
{
    // PORTED_RVA: 0x539122c
    // PORTED_RVA: 0x53912ac
    // PORTED_RVA: 0x5391394
    // PORTED_RVA: 0x5391484
    // PORTED_RVA: 0x53914c0
    // PORTED_RVA: 0x53914e0
    // PORTED_RVA: 0x53915d8
    // PORTED_RVA: 0x5391660
    // PORTED_RVA: 0x5391784
    // PORTED_RVA: 0x53917dc
    public record KefirIdProviderInfo
    {
        // PORTED_RVA: 0x539128c
        // PORTED_RVA: 0x5391294
        public KefirIdProviderType Type { get; set; }

        // PORTED_RVA: 0x539129c
        // PORTED_RVA: 0x53912a4
        public IKefirIdProvider Provider { get; set; }

        // PORTED_RVA: 0x5391204
        public KefirIdProviderInfo(KefirIdProviderType Type, IKefirIdProvider Provider)
        {
            this.Type = Type;
            this.Provider = Provider;
        }

        // PORTED_RVA: 0x539181c
        public void Deconstruct(out KefirIdProviderType Type, out IKefirIdProvider Provider)
        {
            Type = this.Type;
            Provider = this.Provider;
        }
    }
}
