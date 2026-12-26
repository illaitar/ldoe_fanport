// PORTED_CLASS: Client.Auth.KefirId.Browser.BrowserKefirIdProvider
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId.Browser
{
    public abstract class BrowserKefirIdProvider : IKefirIdProvider
    {
        private readonly KefirIdProviderType _providerType;
        private readonly string _slug;
        private readonly KefirIdBrowserSettings _settings;
        private readonly IKefirIdEndpointResolver _endpoints;
        private readonly BrowserSignInFlow _flow;
        private readonly IKefirIdNicknameSource _nickname;

        // PORTED_RVA: 0x53bde8c
        protected BrowserKefirIdProvider(
            KefirIdProviderType providerType,
            string slug,
            KefirIdBrowserSettings settings,
            IKefirIdEndpointResolver endpoints,
            BrowserSignInFlow flow,
            IKefirIdNicknameSource nickname)
        {
            _providerType = providerType;
            _slug = slug;
            _settings = settings;
            _endpoints = endpoints;
            _flow = flow;
            _nickname = nickname;
        }

        // PORTED_RVA: 0x53bdf24
        // PORTED_RVA: 0x53bdfec
        // PORTED_RVA: 0x53bec54
        public async IAwaiter<IEither<SignInFailure, string>> LogIn()
        {
            KefirIdEndpoint endpoint = await _endpoints.Resolve();
            if (endpoint == null)
            {
                CrashlyticsManager.LogException(
                    new FirstCustomException("[KefirIdBrowser] Browser sign-in url is not configured", new StackTrace().ToString()));
                return new Left<SignInFailure, string>(
                    new SignInFailure.NotSupported("browser sign-in url is not configured"));
            }

            KefirIdBrowserSettings resolved = _settings with
            {
                UrlTemplate = endpoint.SignInUrlTemplate,
                RedirectUri = endpoint.RedirectUri(_settings.ClientId),
            };
            return await _flow.Start(_providerType, resolved.ForProvider(_slug), _nickname.Nickname);
        }
    }
}
