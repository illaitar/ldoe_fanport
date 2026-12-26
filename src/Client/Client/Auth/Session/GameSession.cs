// PORTED_CLASS: Client.Auth.Session.GameSession
using System;
using Assets.Core.Manager;

namespace Client.Auth.Session
{
    public sealed class GameSession : IGameSession
    {
        // PORTED_RVA: 0x536e1f8
        // PORTED_RVA: 0x536e2a8
        public event Action<PlayerIdentity> IdentityChanged;

        // PORTED_RVA: 0x536e1a8
        // PORTED_RVA: 0x536e1b0
        public PlayerIdentity Identity { get; private set; } = PlayerIdentity.Empty;

        // PORTED_RVA: 0x536e1b8
        // PORTED_RVA: 0x536e1c0
        public bool IsActive { get; private set; }

        // PORTED_RVA: 0x536e1c8
        // PORTED_RVA: 0x536e1d0
        public SessionOpening Opening { get; private set; }

        // PORTED_RVA: 0x536e1d8
        // PORTED_RVA: 0x536e1e0
        public SessionClosure Closure { get; private set; }

        // PORTED_RVA: 0x536e1e8
        // PORTED_RVA: 0x536e1f0
        public string AuthToken { get; private set; }

        // PORTED_RVA: 0x536e620
        public GameSession()
        {
        }

        // PORTED_RVA: 0x536e358
        public void Open(SessionOpening opening, string authToken)
        {
            IsActive = true;
            Opening = opening;
            Closure = null;
            AuthToken = authToken;
        }

        // PORTED_RVA: 0x536e3a0
        public void Close(SessionClosure closure)
        {
            Closure = closure;
            IsActive = false;
        }

        // PORTED_RVA: 0x536e3ac
        public void SetUid(string uid)
        {
            if (string.Equals(uid, Identity.Uid, StringComparison.Ordinal))
            {
                return;
            }

            Publish(Identity with { Uid = uid });
        }

        // PORTED_RVA: 0x536e4f8
        public void SetKefirId(string kefirId)
        {
            if (string.Equals(kefirId, Identity.KefirId, StringComparison.Ordinal))
            {
                return;
            }

            Publish(Identity with { KefirId = kefirId });
        }

        // PORTED_RVA: 0x536e570
        public void ClearIdentity()
        {
            AuthToken = null;
            if (Identity == PlayerIdentity.Empty)
            {
                return;
            }

            Publish(PlayerIdentity.Empty);
        }

        // PORTED_RVA: 0x536e424
        private void Publish(PlayerIdentity identity)
        {
            bool uidChanged = !string.Equals(identity.Uid, Identity.Uid, StringComparison.Ordinal);
            Identity = identity;
            if (uidChanged)
            {
                CrashlyticsManager.SetUserUid(identity.Uid);
            }

            IdentityChanged?.Invoke(identity);
        }
    }
}
