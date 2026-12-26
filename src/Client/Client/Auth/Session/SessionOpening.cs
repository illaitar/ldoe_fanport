// PORTED_CLASS: Client.Auth.Session.SessionOpening
using Client.Auth.Service;

namespace Client.Auth.Session
{
    public sealed class SessionOpening
    {
        public readonly SessionIntent Intent;
        public readonly TokenSource Source;
        public readonly bool NewAccount;

        // PORTED_RVA: 0x537dc1c
        public bool IsSignIn => Source == TokenSource.Guest || Source == TokenSource.KefirId || Source == TokenSource.LegacyPair;

        // PORTED_RVA: 0x537b9f8
        public SessionOpening(SessionIntent intent, TokenSource source, bool newAccount)
        {
            Intent = intent;
            Source = source;
            NewAccount = newAccount;
        }
    }
}
