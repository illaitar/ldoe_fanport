// PORTED_CLASS: Client.Auth.KefirId.HuaweiSdkMigrationTokenClient
using Client.Auth.KefirId.Contract;
using Client.Auth.KefirId.Huawei;
using Client.Auth.Session;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId
{
    public sealed class HuaweiSdkMigrationTokenClient : IHuaweiTokenClient
    {
        private readonly IKefirIdTokenClient _tokenClient;
        private readonly IGameSessionManager _gameSessionManager;

        // PORTED_RVA: 0x538e438
        public HuaweiSdkMigrationTokenClient(IKefirIdTokenClient tokenClient, IGameSessionManager gameSessionManager)
        {
            _tokenClient = tokenClient;
            _gameSessionManager = gameSessionManager;
        }

        // PORTED_RVA: 0x538e47c
        // PORTED_RVA: 0x538e564
        // PORTED_RVA: 0x538f1b8
        public async IAwaiter<IEither<SignInFailure, string>> LoginHuaweiSdk(HuaweiCredential huaweiCredential)
        {
            var forwardTokenResult = await _gameSessionManager.GetForwardToken();
            if (forwardTokenResult.IsRight)
            {
                var creds = new HuaweiSdkMigrationCredentials(huaweiCredential.IdToken, forwardTokenResult.AsRight);
                return await _tokenClient.LoginHuaweiSdkMigration(creds, huaweiCredential.Nickname ?? string.Empty);
            }

            string reason = forwardTokenResult.AsLeft.Reason;
            if (reason != "database.user_not_found" && reason != "sign_in_required")
                return new Left<SignInFailure, string>(new SignInFailure.NetworkError(reason));

            var fallbackCreds = new HuaweiSdkMigrationCredentials(huaweiCredential.IdToken, null);
            return await _tokenClient.LoginHuaweiSdkMigration(fallbackCreds, huaweiCredential.Nickname ?? string.Empty);
        }
    }
}
