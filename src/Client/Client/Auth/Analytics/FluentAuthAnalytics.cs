// PORTED_CLASS: Client.Auth.Analytics.FluentAuthAnalytics
using Assets.Core.Manager;

namespace Client.Auth.Analytics
{
    public sealed class FluentAuthAnalytics : IAuthAnalytics
    {
        private readonly AnalyticsManager _analytics;
        private readonly IAppClientInfo _appClientInfo;

        // PORTED_RVA: 0x53c5280
        public FluentAuthAnalytics(AnalyticsManager analytics, IAppClientInfo appClientInfo)
        {
            _analytics = analytics;
            _appClientInfo = appClientInfo;
        }

        // PORTED_RVA: 0x53c52c4
        public void TrackLogin(string source, string kefirId)
        {
            TrackDb(source, AuthAnalyticsConsts.Label.Login, kefirId);
        }

        // PORTED_RVA: 0x53c53c8
        public void TrackGuestLogin(string source)
        {
            TrackDb(source, AuthAnalyticsConsts.Label.LoginGuest, _appClientInfo.DeviceId);
        }

        // PORTED_RVA: 0x53c549c
        public void TrackLegacyLogin(string uid)
        {
            TrackDb(AuthAnalyticsConsts.Action.Auto, AuthAnalyticsConsts.Label.LoginLegacy, uid);
        }

        // PORTED_RVA: 0x53c550c
        public void TrackLogout(string kefirId)
        {
            TrackDb(AuthAnalyticsConsts.Action.Settings, AuthAnalyticsConsts.Label.Logout, kefirId);
        }

        // PORTED_RVA: 0x53c557c
        public void TrackLinkConnect(string kefirId)
        {
            TrackDb(AuthAnalyticsConsts.Action.Kefir, AuthAnalyticsConsts.Label.Connect, kefirId);
        }

        // PORTED_RVA: 0x53c55ec
        public void TrackButtonClick(string buttonId)
        {
            TrackDb(AuthAnalyticsConsts.Action.ButtonClick, buttonId, string.Empty);
        }

        // PORTED_RVA: 0x53c5324
        private void TrackDb(string action, string label, string subLabel)
        {
            _analytics.CustomTrack(true, false, AuthAnalyticsConsts.Category, action, label, 1, subLabel ?? string.Empty, null);
        }
    }
}
