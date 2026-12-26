// PORTED_CLASS: Client.Auth.Factories.PlatformSignInFactory
using System;
using System.Collections.Generic;
using Client.Auth.KefirId;
using Client.Auth.KefirId.Apple;
using Client.Auth.KefirId.GameCenter;
using Client.Auth.KefirId.Gpgs;
using Client.Auth.KefirId.Huawei;
using Client.Auth.Session;

namespace Client.Auth.Factories
{
    public class PlatformSignInFactory
    {
        private readonly IKefirIdTokenClient _tokenClient;
        private readonly TimeSpan _signatureTimeout;
        private readonly IPlatformSdkSource _sdkSource;
        private readonly IGameSessionManager _gameSessionManager;
        private readonly bool _useHuaweiSdkMigrationEndpoint;

        // PORTED_RVA: 0x53c3a20
        public PlatformSignInFactory(
            IKefirIdTokenClient tokenClient,
            float signatureTimeoutSeconds,
            IPlatformSdkSource sdkSource,
            IGameSessionManager gameSessionManager,
            bool useHuaweiSdkMigrationEndpoint)
        {
            _tokenClient = tokenClient;
            _signatureTimeout = TimeSpan.FromSeconds(signatureTimeoutSeconds);
            _sdkSource = sdkSource;
            _gameSessionManager = gameSessionManager;
            _useHuaweiSdkMigrationEndpoint = useHuaweiSdkMigrationEndpoint;
        }

        // PORTED_RVA: 0x53c3af4
        public KefirIdProviderInfo[] CreatePlatformSignIn()
        {
            var providers = new List<KefirIdProviderInfo>();

            IGameCenterSdk gameCenter = _sdkSource.CreateGameCenter();
            if (gameCenter != null)
                providers.Add(new KefirIdProviderInfo(KefirIdProviderType.AppleGameCenter, new GameCenterKefirIdProvider(gameCenter, _tokenClient, _signatureTimeout)));

            IAppleSignInSdk apple = _sdkSource.CreateAppleSignIn();
            if (apple != null)
                providers.Add(new KefirIdProviderInfo(KefirIdProviderType.AppleSignIn, new AppleSdkKefirIdProvider(apple, _tokenClient)));

            IGpgsSignInSdk gpgs = _sdkSource.CreateGpgs();
            if (gpgs != null)
                providers.Add(new KefirIdProviderInfo(KefirIdProviderType.GooglePlayGames, new GpgsKefirIdProvider(gpgs, _tokenClient)));

            IHuaweiSignInSdk huawei = _sdkSource.CreateHuawei();
            if (huawei != null)
            {
                IHuaweiTokenClient huaweiTokenClient = TokenClientBuilder.BuildHuaweiTokenClient(_tokenClient, _gameSessionManager, _useHuaweiSdkMigrationEndpoint);
                providers.Add(new KefirIdProviderInfo(KefirIdProviderType.HuaweiMobileServices, new HuaweiKefirIdProvider(huawei, huaweiTokenClient)));
            }

            return providers.ToArray();
        }
    }
}
