// PORTED_CLASS: Client.Auth.Analytics.AuthSessionTracker
using System;
using Client.Auth.Service;
using Client.Auth.Session;

namespace Client.Auth.Analytics
{
    public sealed class AuthSessionTracker : IDisposable
    {
        private readonly IGameSessionManager _sessions;
        private readonly IAuthAnalytics _analytics;
        private string _nextSignInSource = AuthAnalyticsConsts.Action.Auto;
        private bool _loginPending;
        private string _loginSource;

        // PORTED_RVA: 0x53c4754
        public AuthSessionTracker(IGameSessionManager sessions, IAuthAnalytics analytics)
        {
            _sessions = sessions;
            _analytics = analytics;
            _sessions.SessionOpened += OnSessionOpened;
            _sessions.Linked += OnLinked;
            _sessions.CurrentSession.IdentityChanged += OnIdentityChanged;
        }

        // PORTED_RVA: 0x53c4a94
        public void MarkSettingsSwitch()
        {
            _nextSignInSource = AuthAnalyticsConsts.Action.Settings;
        }

        // PORTED_RVA: 0x53c4ae0
        private void OnSessionOpened(IGameSession session)
        {
            string source = _nextSignInSource;
            _nextSignInSource = AuthAnalyticsConsts.Action.Auto;
            _loginPending = false;
            TokenSource tokenSource = session.Opening.Source;
            if (tokenSource == TokenSource.KefirId)
            {
                _loginSource = source;
                _loginPending = true;
            }
            else if (tokenSource == TokenSource.Guest)
            {
                _analytics.TrackGuestLogin(source);
            }
        }

        // PORTED_RVA: 0x53c4c84
        private void OnIdentityChanged(PlayerIdentity identity)
        {
            if (!_loginPending)
                return;
            _loginPending = false;
            if (identity.KefirIdLinked)
                _analytics.TrackLogin(_loginSource, identity.KefirId);
        }

        // PORTED_RVA: 0x53c4d64
        private void OnLinked()
        {
            _analytics.TrackLinkConnect(_sessions.CurrentSession.Identity.KefirId);
        }

        // PORTED_RVA: 0x53c4f00
        public void Dispose()
        {
            _sessions.SessionOpened -= OnSessionOpened;
            _sessions.Linked -= OnLinked;
            _sessions.CurrentSession.IdentityChanged -= OnIdentityChanged;
        }
    }
}
