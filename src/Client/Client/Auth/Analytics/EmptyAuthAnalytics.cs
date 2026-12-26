// PORTED_CLASS: Client.Auth.Analytics.EmptyAuthAnalytics
namespace Client.Auth.Analytics
{
    public sealed class EmptyAuthAnalytics : IAuthAnalytics
    {
        private static EmptyAuthAnalytics _instance;

        // PORTED_RVA: 0x53c51e4
        public static EmptyAuthAnalytics Instance => _instance ?? (_instance = new EmptyAuthAnalytics());

        // PORTED_RVA: 0x53c5268
        public void TrackLogin(string source, string kefirId)
        {
        }

        // PORTED_RVA: 0x53c526c
        public void TrackGuestLogin(string source)
        {
        }

        // PORTED_RVA: 0x53c5270
        public void TrackLegacyLogin(string uid)
        {
        }

        // PORTED_RVA: 0x53c5274
        public void TrackLogout(string kefirId)
        {
        }

        // PORTED_RVA: 0x53c5278
        public void TrackLinkConnect(string kefirId)
        {
        }

        // PORTED_RVA: 0x53c527c
        public void TrackButtonClick(string buttonId)
        {
        }

        // PORTED_RVA: 0x53c5260
        public EmptyAuthAnalytics()
        {
        }
    }
}
