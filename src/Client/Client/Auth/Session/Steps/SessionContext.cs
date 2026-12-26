// PORTED_CLASS: Client.Auth.Session.Steps.SessionContext
using Client.Auth.Service;

namespace Client.Auth.Session.Steps
{
    public sealed class SessionContext
    {
        public SessionIntent Intent = new SessionIntent.Auto();
        public TokenAcquired TokenInfo;
        public TokenFailure TokenFailure;
        public RoomFailure RoomFailure;
        public string Token;
        public SessionClosure Closure;

        // PORTED_RVA: 0x537a5f4
        public SessionContext()
        {
        }
    }
}
