// PORTED_CLASS: Client.Auth.Service.AuthFailure
namespace Client.Auth.Service
{
    // PORTED_RVA: 0x537f0d0
    // PORTED_RVA: 0x537f150
    // PORTED_RVA: 0x537f22c
    // PORTED_RVA: 0x537f310
    // PORTED_RVA: 0x537f344
    // PORTED_RVA: 0x537f35c
    // PORTED_RVA: 0x537f468
    // PORTED_RVA: 0x537f554
    // PORTED_RVA: 0x537f5b8
    // PORTED_RVA: 0x537f610
    public sealed record AuthFailure
    {
        // PORTED_RVA: 0x537f130
        // PORTED_RVA: 0x537f138
        public string Reason { get; set; }

        // PORTED_RVA: 0x537f140
        // PORTED_RVA: 0x537f148
        public bool Transport { get; set; }

        // PORTED_RVA: 0x537f0a0
        public AuthFailure(string Reason, bool Transport)
        {
            this.Reason = Reason;
            this.Transport = Transport;
        }

        // PORTED_RVA: 0x537f654
        public void Deconstruct(out string Reason, out bool Transport)
        {
            Reason = this.Reason;
            Transport = this.Transport;
        }
    }
}
