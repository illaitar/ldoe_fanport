// PORTED_CLASS: Client.Auth.KefirId.Huawei.HuaweiKefirIdProvider
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId.Huawei
{
    public sealed class HuaweiKefirIdProvider : IKefirIdProvider
    {
        private readonly IHuaweiSignInSdk _sdk;
        private readonly IHuaweiTokenClient _tokenClient;

        // PORTED_RVA: 0x53990c0
        public HuaweiKefirIdProvider(IHuaweiSignInSdk sdk, IHuaweiTokenClient tokenClient)
        {
            _sdk = sdk;
            _tokenClient = tokenClient;
        }

        // PORTED_RVA: 0x5399104
        // PORTED_RVA: 0x53992dc
        // PORTED_RVA: 0x5399ae0
        public async IAwaiter<IEither<SignInFailure, string>> LogIn()
        {
            var signInResult = await _sdk.SignIn();
            if (signInResult.IsLeft)
                return Fail(signInResult.AsLeft);

            return await _tokenClient.LoginHuaweiSdk(signInResult.AsRight);
        }

        // PORTED_RVA: 0x53991cc
        private IEither<SignInFailure, string> Fail(HuaweiSignInFailure failure)
        {
            SignInFailure mapped;
            if (failure.Kind == HuaweiSignInFailureKind.Network)
                mapped = new SignInFailure.NetworkError(failure.Message);
            else if (failure.Kind == HuaweiSignInFailureKind.Cancelled)
                mapped = new SignInFailure.Cancelled();
            else
                mapped = new SignInFailure.SdkError(failure.Message);
            return new Left<SignInFailure, string>(mapped);
        }
    }
}
