// PORTED_CLASS: Client.Auth.KefirId.TokenClientBuilder
using Assets.Core.Any;
using Client.Auth.Session;
using Framework.Http.HttpTransport;

namespace Client.Auth.KefirId
{
    public static class TokenClientBuilder
    {
        // PORTED_RVA: 0x5398784
        public static IKefirIdTokenClient BuildTokenClient(
            KefirIdSettings kefirIdSettings,
            IHttpTransport transport,
            string deviceId,
            bool forceRegister)
        {
            var endpoints = new SwitchModel<KefirIdEndpoint>(kefirIdSettings.Endpoints);
            var settings = new KefirIdApiSettings(endpoints, kefirIdSettings.ClientId, forceRegister);
            return new KefirIdTokenClient(transport, settings, deviceId);
        }

        // PORTED_RVA: 0x539888c
        public static IHuaweiTokenClient BuildHuaweiTokenClient(
            IKefirIdTokenClient tokenClient,
            IGameSessionManager gameSessionManager,
            bool huaweiSdkMigration)
        {
            if (huaweiSdkMigration)
                return new HuaweiSdkMigrationTokenClient(tokenClient, gameSessionManager);
            return new HuaweiSdkTokenClient(tokenClient);
        }
    }
}
