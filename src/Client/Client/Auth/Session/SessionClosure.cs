// PORTED_CLASS: Client.Auth.Session.SessionClosure
namespace Client.Auth.Session
{
    public sealed class SessionClosure
    {
        public readonly string Reason;
        public readonly bool Requested;

        // PORTED_RVA: 0x53795a0
        public SessionClosure(string reason, bool requested)
        {
            Reason = reason;
            Requested = requested;
        }
    }
}
