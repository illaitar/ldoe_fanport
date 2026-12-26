// PORTED_CLASS: Client.Auth.KefirId.HuaweiSdkTokenClient
using Client.Auth.KefirId.Contract;
using Client.Auth.KefirId.Huawei;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId
{
    public sealed class HuaweiSdkTokenClient : IHuaweiTokenClient
    {
        private readonly IKefirIdTokenClient _tokenClient;

        // PORTED_RVA: 0x538f210
        public HuaweiSdkTokenClient(IKefirIdTokenClient tokenClient)
        {
            _tokenClient = tokenClient;
        }

        // PORTED_RVA: 0x538f240
        public IAwaiter<IEither<SignInFailure, string>> LoginHuaweiSdk(HuaweiCredential huaweiCredential)
        {
            var creds = new HuaweiSdkCredentials(huaweiCredential.IdToken);
            return _tokenClient.LoginHuaweiSdk(creds, huaweiCredential.Nickname ?? string.Empty);
        }
    }
}
