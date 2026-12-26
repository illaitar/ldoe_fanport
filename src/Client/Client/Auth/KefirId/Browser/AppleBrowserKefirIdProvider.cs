// PORTED_CLASS: Client.Auth.KefirId.Browser.AppleBrowserKefirIdProvider
namespace Client.Auth.KefirId.Browser
{
    public sealed class AppleBrowserKefirIdProvider : BrowserKefirIdProvider
    {
        // PORTED_RVA: 0x53bde10
        public AppleBrowserKefirIdProvider(
            KefirIdBrowserSettings settings,
            IKefirIdEndpointResolver endpoints,
            BrowserSignInFlow flow,
            IKefirIdNicknameSource nickname)
            : base(KefirIdProviderType.AppleSignInBrowser, "apple", settings, endpoints, flow, nickname)
        {
        }
    }
}
