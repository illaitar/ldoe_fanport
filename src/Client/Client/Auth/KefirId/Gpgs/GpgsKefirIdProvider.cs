// PORTED_CLASS: Client.Auth.KefirId.Gpgs.GpgsKefirIdProvider
using Client.Auth.KefirId.Contract;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId.Gpgs
{
    public sealed class GpgsKefirIdProvider : IKefirIdProvider
    {
        private readonly IGpgsSignInSdk _sdk;
        private readonly IKefirIdTokenClient _tokenClient;

        // PORTED_RVA: 0x539e1fc
        public GpgsKefirIdProvider(IGpgsSignInSdk sdk, IKefirIdTokenClient tokenClient)
        {
            _sdk = sdk;
            _tokenClient = tokenClient;
        }

        // PORTED_RVA: 0x539e240
        // PORTED_RVA: 0x539e308
        // PORTED_RVA: 0x539ec04
        public async IAwaiter<IEither<SignInFailure, string>> LogIn()
        {
            var signInResult = await _sdk.SignIn();
            if (signInResult.IsLeft)
                return new Left<SignInFailure, string>(new SignInFailure.SdkError(signInResult.AsLeft.Message));

            GpgsCredential credential = signInResult.AsRight;
            var gpCreds = new GooglePlayCredentials(credential.AuthCode);
            return await _tokenClient.LoginGooglePlay(gpCreds, credential.Nickname ?? string.Empty);
        }
    }
}
