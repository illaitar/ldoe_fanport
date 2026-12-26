// PORTED_CLASS: Client.Auth.Payments.OpsTokenFailure
namespace Client.Auth.Payments
{
    // PORTED_RVA: 0x538df9c
    // PORTED_RVA: 0x538e00c
    // PORTED_RVA: 0x538e0e8
    // PORTED_RVA: 0x538e160
    // PORTED_RVA: 0x538e194
    // PORTED_RVA: 0x538e1ac
    // PORTED_RVA: 0x538e280
    // PORTED_RVA: 0x538e330
    // PORTED_RVA: 0x538e394
    // PORTED_RVA: 0x538e3ec
    public sealed record OpsTokenFailure
    {
        // PORTED_RVA: 0x538dffc
        // PORTED_RVA: 0x538e004
        public string Reason { get; set; }

        // PORTED_RVA: 0x538d714
        public OpsTokenFailure(string Reason)
        {
            this.Reason = Reason;
        }

        // PORTED_RVA: 0x538e424
        public void Deconstruct(out string Reason)
        {
            Reason = this.Reason;
        }
    }
}
