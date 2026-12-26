// PORTED_CLASS: Client.Auth.Service.TokenFailure
namespace Client.Auth.Service
{
    public sealed class TokenFailure
    {
        // PORTED_RVA: 0x538d5a4
        public string Reason { get; }

        // PORTED_RVA: 0x538d5ac
        public bool IntentRejected { get; }

        // PORTED_RVA: 0x5380c58
        public TokenFailure(string reason, bool intentRejected = false)
        {
            Reason = reason;
            IntentRejected = intentRejected;
        }
    }
}
