// PORTED_CLASS: Client.Auth.Analytics.IAuthAnalytics
namespace Client.Auth.Analytics
{
    public interface IAuthAnalytics
    {
        void TrackLogin(string source, string kefirId);
        void TrackGuestLogin(string source);
        void TrackLegacyLogin(string uid);
        void TrackLogout(string kefirId);
        void TrackLinkConnect(string kefirId);
        void TrackButtonClick(string buttonId);
    }
}
