// PORTED_CLASS: Client.Auth.KefirId.Browser.GoogleBrowserKefirIdProvider
namespace Client.Auth.KefirId.Browser
{
    public sealed class GoogleBrowserKefirIdProvider : BrowserKefirIdProvider
    {
        // PORTED_RVA: 0x53c066c
        public GoogleBrowserKefirIdProvider(
            KefirIdBrowserSettings settings,
            IKefirIdEndpointResolver endpoints,
            BrowserSignInFlow flow,
            IKefirIdNicknameSource nickname)
            : base(KefirIdProviderType.GoogleSignInBrowser, "google", settings, endpoints, flow, nickname)
        {
        }
    }
}
