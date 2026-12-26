namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class AuthInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "auth_init";
        public override string StepDescription => "Подготовка auth-контура (авторизация, KefirID)";

        public AuthInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Client.Auth.Service.IAuthService authService = CreateAuthService();
            global::Client.Auth.Service.IAuthenticationController authController = CreateAuthController(authService);
            global::Client.Auth.KefirId.IKefirIdService kefirIdService = CreateKefirIdService();
            global::Client.Auth.Session.AccountPeek accountPeek = CreateAccountPeek(authService);
            global::Client.Auth.Payments.IOpsTokenProvider opsTokenProvider = CreateOpsTokenProvider(authService);
            string jwt = RecoverBrowserSignIn();

            _manager.KefirIdService = kefirIdService;
            _manager.AccountPeek = accountPeek;
            _manager.OpsTokenProvider = opsTokenProvider;
            _manager.GameSessionManager.Initialize(
                authController,
                _manager.RequestManager.BtlConnection,
                _manager.CryptoManager.UidAuthStore,
                _manager.RequestManager.ConnectionParams.HttpMaxCount);

            CallCompleted();
            if (!string.IsNullOrEmpty(jwt))
            {
                ApplyStartupSignIn(jwt);
            }
        }

        private async void ApplyStartupSignIn(string jwt)
        {
            global::Assets.Core.Game.Dialogs.Auth.SignInDialogController signInDialog = _manager.ModalDialogsManager.SignInDialog;
            global::Client.Auth.Session.IGameSession session = _manager.GameSessionManager.CurrentSession;
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(
                () => (signInDialog.IsShow && !session.IsActive) || _manager.LoadCompleted);
            _manager.ModalDialogsManager.KefirIdProviderDialog.Login(jwt);
        }

        private global::Client.Auth.Session.AccountPeek CreateAccountPeek(global::Client.Auth.Service.IAuthService authService)
        {
            global::LdoeClient.Network.INetworkClientPeer networkPeer = _manager.RequestManager.NetworkClientHost.Create("peek", false);
            global::Assets.Core.Manager.BtlConnectManager.ClientUdpWrapper udpWrapper = new global::Assets.Core.Manager.BtlConnectManager.ClientUdpWrapper(
                networkPeer,
                _manager.AnalyticsManager,
                _manager.RequestManager.NetworkContext.RealNow,
                null,
                _manager.ConnectionInfo.EnableStatistcs,
                false);
            return new global::Client.Auth.Session.AccountPeek(
                authService,
                udpWrapper,
                _manager.CryptoManager,
                global::Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadChapterOrder.From(_manager.References.TrophyRoad),
                _manager.VersionSync,
                _manager.RequestManager.SpecInfo);
        }

        private global::Client.Auth.KefirId.IKefirIdService CreateKefirIdService()
        {
            global::Client.Auth.KefirId.KefirIdSettings kefirIdSettings = _manager.ConnectionInfo.KefirIdSettings;
            global::Client.Auth.KefirId.IKefirIdTokenClient tokenClient = global::Client.Auth.KefirId.TokenClientBuilder.BuildTokenClient(
                _manager.ConnectionInfo.KefirIdSettings,
                _manager.NetworkContext.HttpTransport,
                _context.AppClientInfo.DeviceId,
                true);
            global::Client.Auth.KefirId.Browser.KefirIdBrowserSettings browserSettings = CreateKefirIdBrowserSettings();
            global::Client.Auth.KefirId.Browser.ISignInBrowser signInBrowser = CreateSignInBrowser();
            global::Client.Auth.KefirId.Browser.KefirIdSignInState signInState = new global::Client.Auth.KefirId.Browser.KefirIdSignInState(
                _context.AppClientInfo.DeviceId,
                global::UnityEngine.Application.version);
            global::Client.Auth.KefirId.Browser.BrowserSignInFlow flow = new global::Client.Auth.KefirId.Browser.BrowserSignInFlow(
                signInState,
                signInBrowser,
                global::Assets.Core.Extensions.FrameworkAsyncExtensions.Delay);
            global::Assets.Core.Manager.PlayerNicknameSource nicknameSource = new global::Assets.Core.Manager.PlayerNicknameSource(_manager);

            global::System.Collections.Generic.List<global::Client.Auth.KefirId.KefirIdProviderInfo> providers =
                new global::System.Collections.Generic.List<global::Client.Auth.KefirId.KefirIdProviderInfo>();
            if (!global::Assets.Core.Any.GooglePlayGamesPcHelper.IsGooglePlayGamesPc())
            {
                providers.Add(new global::Client.Auth.KefirId.KefirIdProviderInfo(
                    global::Client.Auth.KefirId.KefirIdProviderType.GoogleSignInBrowser,
                    new global::Client.Auth.KefirId.Browser.GoogleBrowserKefirIdProvider(browserSettings, tokenClient, flow, nicknameSource)));
                providers.Add(new global::Client.Auth.KefirId.KefirIdProviderInfo(
                    global::Client.Auth.KefirId.KefirIdProviderType.AppleSignInBrowser,
                    new global::Client.Auth.KefirId.Browser.AppleBrowserKefirIdProvider(browserSettings, tokenClient, flow, nicknameSource)));
            }

            global::Client.Auth.Factories.IPlatformSdkSource platformSdkSource = CreatePlatformSdkSource();
            global::Client.Auth.Factories.PlatformSignInFactory platformSignInFactory = new global::Client.Auth.Factories.PlatformSignInFactory(
                tokenClient,
                kefirIdSettings.SdkSignatureTimeoutSeconds,
                platformSdkSource,
                _manager.GameSessionManager,
                _manager.ConnectionInfo.HuaweiMigrationSettings.UseHuaweiSdkMigrationEndpoint);
            providers.AddRange(platformSignInFactory.CreatePlatformSignIn());

            return new global::Client.Auth.KefirId.KefirIdService(providers, tokenClient);
        }

        private static global::Client.Auth.KefirId.Browser.ISignInBrowser CreateSignInBrowser()
        {
            return global::Assets.Core.Helpers.UiTestSettingsContainer.SignInBrowser
                ?? new global::Client.Auth.KefirId.Browser.UnitySignInBrowser();
        }

        private static global::Client.Auth.Factories.IPlatformSdkSource CreatePlatformSdkSource()
        {
            return new global::Client.Auth.Factories.GpgsPlatformSdkSource();
        }

        private global::Client.Auth.KefirId.Browser.KefirIdBrowserSettings CreateKefirIdBrowserSettings()
        {
            global::Client.Auth.KefirId.KefirIdSettings settings = _manager.ConnectionInfo.KefirIdSettings;
            return new global::Client.Auth.KefirId.Browser.KefirIdBrowserSettings(
                null,
                settings.ClientId,
                null,
                settings.Scope,
                global::System.TimeSpan.FromSeconds(settings.DeeplinkAuthorizationTimeoutInSeconds),
                global::System.TimeSpan.FromSeconds(2.0));
        }

        private string RecoverBrowserSignIn()
        {
            global::Client.Auth.KefirId.Browser.KefirIdSignInState signInState = new global::Client.Auth.KefirId.Browser.KefirIdSignInState(
                _context.AppClientInfo.DeviceId,
                global::UnityEngine.Application.version);
            global::System.TimeSpan lifetime = global::System.TimeSpan.FromSeconds(_manager.ConnectionInfo.KefirIdSettings.DeeplinkAuthorizationTimeoutInSeconds);
            string url = global::Assets.Core.Helpers.UiTestSettingsContainer.StartupUrl ?? global::UnityEngine.Application.absoluteURL;
            string jwt = new global::Client.Auth.KefirId.Browser.BrowserSignInRecovery(signInState).TryRecover(url, lifetime);
            if (jwt != null)
            {
                global::Assets.Core.Manager.CrashlyticsManager.LogCustom("[browser] Kefir ID jwt recovered from the launch deeplink");
            }

            return jwt;
        }

        private bool UseClientMock()
        {
            return (_manager.ConnectionInfo.EnableAuthServiceMock || global::Utils.Options.IsOfflineServer)
                && !global::Core.Manager.GameLoader.GameLoadSteps.AuthMockAutostartStep.ExternalMockRequested;
        }

        private global::Client.Auth.Service.IAuthService CreateAuthService()
        {
            return UseClientMock() ? CreateMockAuthService() : CreateGhkAuthService();
        }

        private global::Client.Auth.Service.IAuthenticationController CreateAuthController(global::Client.Auth.Service.IAuthService authService)
        {
            global::Client.Auth.Storage.IAuthTokenStore tokenStore = CreateAuthTokenStore();
            return new global::Client.Auth.Service.AuthenticationController(
                authService,
                tokenStore,
                _manager.CryptoManager.UidAuthStore,
                () => _context.AppClientInfo.DeviceId,
                _manager.Context.AuthAnalytics);
        }

        private global::Client.Auth.Storage.IAuthTokenStore CreateAuthTokenStore()
        {
            return new global::Client.Auth.Storage.KeyStoreAuthTokenStore(_manager.Context.KeyStore);
        }

        private global::Client.Auth.Service.IAuthService CreateGhkAuthService()
        {
            global::Client.Auth.Service.AuthServiceSettings settings = _manager.ConnectionInfo.AuthServiceSettings;
            global::Framework.Http.Protocol.Ghk.GhkProtocol protocol = new global::Framework.Http.Protocol.Ghk.GhkProtocol(_manager.NetworkContext.HttpTransport);
            global::Assets.Core.Any.SwitchModel<string> urls = new global::Assets.Core.Any.SwitchModel<string>(settings.Urls);
            return new global::Client.Auth.Service.GhkAuthService(protocol, urls);
        }

        private global::Client.Auth.Payments.IOpsTokenProvider CreateOpsTokenProvider(global::Client.Auth.Service.IAuthService authService)
        {
            if (UseClientMock())
            {
                return new global::Client.Auth.Payments.DisabledOpsTokenProvider("auth service mock");
            }

            return new global::Client.Auth.Payments.GhkOpsTokenProvider(authService, _manager.GameSessionManager.CurrentSession);
        }

        private global::Client.Auth.Service.IAuthService CreateMockAuthService()
        {
            int timeout = _manager.ConnectionInfo.HostParams["time_out"].AsInt();
            global::Assets.Core.Manager.BtlConnectManager.HttpHost httpHost = new global::Assets.Core.Manager.BtlConnectManager.HttpHost(
                _manager.AnalyticsManager,
                _manager.NetworkLogsManager,
                _manager.RequestManager.ServerEndpoint,
                _manager,
                timeout,
                _manager.RequestManager.NetworkContext);
            return new global::Client.Auth.Service.MockAuthService(httpHost, _manager.CryptoManager.UidAuthStore);
        }
    }
}
