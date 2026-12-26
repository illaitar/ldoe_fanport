// PORTED_CLASS: Client.Auth.Service.LinkFailure
namespace Client.Auth.Service
{
    public sealed class LinkFailure
    {
        // PORTED_RVA: 0x53888f8
        public string Reason { get; }

        // PORTED_RVA: 0x5388900
        public bool Conflict { get; }

        // PORTED_RVA: 0x5384f44
        public LinkFailure(string reason, bool conflict = false)
        {
            Reason = reason;
            Conflict = conflict;
        }
    }
}
