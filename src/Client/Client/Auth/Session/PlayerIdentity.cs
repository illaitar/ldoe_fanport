// PORTED_CLASS: Client.Auth.Session.PlayerIdentity
namespace Client.Auth.Session
{
    // PORTED_RVA: 0x5374ff0
    // PORTED_RVA: 0x5375090
    // PORTED_RVA: 0x537516c
    // PORTED_RVA: 0x5375298
    // PORTED_RVA: 0x5375324
    // PORTED_RVA: 0x537533c
    // PORTED_RVA: 0x5375434
    // PORTED_RVA: 0x537550c
    // PORTED_RVA: 0x5375570
    // PORTED_RVA: 0x53755c8
    public sealed record PlayerIdentity
    {
        // PORTED_RVA: 0x537564c
        public static readonly PlayerIdentity Empty = new PlayerIdentity(string.Empty, null);

        // PORTED_RVA: 0x5375050
        // PORTED_RVA: 0x5375058
        public string Uid { get; set; }

        // PORTED_RVA: 0x5375060
        // PORTED_RVA: 0x5375068
        public string KefirId { get; set; }

        // PORTED_RVA: 0x5375070
        public bool KefirIdLinked => !string.IsNullOrEmpty(KefirId);

        // PORTED_RVA: 0x5374fb4
        public PlayerIdentity(string Uid, string KefirId)
        {
            this.Uid = Uid;
            this.KefirId = KefirId;
        }

        // PORTED_RVA: 0x5375610
        public void Deconstruct(out string Uid, out string KefirId)
        {
            Uid = this.Uid;
            KefirId = this.KefirId;
        }
    }
}
