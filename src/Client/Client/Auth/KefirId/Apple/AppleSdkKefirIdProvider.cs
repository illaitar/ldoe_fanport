// PORTED_CLASS: Client.Auth.KefirId.Apple.AppleSdkKefirIdProvider
using System.Linq;
using Client.Auth.KefirId.Contract;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.KefirId.Apple
{
    public sealed class AppleSdkKefirIdProvider : IKefirIdProvider
    {
        private readonly IAppleSignInSdk _sdk;
        private readonly IKefirIdTokenClient _tokenClient;

        // PORTED_RVA: 0x53c1c54
        public AppleSdkKefirIdProvider(IAppleSignInSdk sdk, IKefirIdTokenClient tokenClient)
        {
            _sdk = sdk;
            _tokenClient = tokenClient;
        }

        // PORTED_RVA: 0x53c1c98
        // PORTED_RVA: 0x53c2154
        // PORTED_RVA: 0x53c2a80
        public async IAwaiter<IEither<SignInFailure, string>> LogIn()
        {
            var signInResult = await _sdk.SignIn();
            if (signInResult.IsLeft)
            {
                AppleSignInFailure failure = signInResult.AsLeft;
                SignInFailure mapped = failure.CancelledByPlayer
                    ? (SignInFailure)new SignInFailure.Cancelled()
                    : new SignInFailure.SdkError(failure.Message);
                return new Left<SignInFailure, string>(mapped);
            }

            AppleSignInCredential credential = signInResult.AsRight;
            var appleCredentials = new AppleSdkCredentials(credential.IdToken);
            string nickname = GetNickname(credential);
            return await _tokenClient.LoginAppleSdk(appleCredentials, nickname);
        }

        // PORTED_RVA: 0x53c1d60
        // PORTED_RVA: 0x53c20a4
        // PORTED_RVA: 0x53c210c
        // PORTED_RVA: 0x53c2114
        private string GetNickname(AppleSignInCredential credential)
        {
            string[] candidates = new string[]
            {
                FullName(credential),
                credential.Nickname,
                credential.Email,
            };
            return candidates.FirstOrDefault(value => !string.IsNullOrEmpty(value)) ?? string.Empty;
        }

        // PORTED_RVA: 0x53c1f04
        // PORTED_RVA: 0x53c2134
        private string FullName(AppleSignInCredential credential)
        {
            string[] parts = new string[]
            {
                credential.GivenName,
                credential.FamilyName,
            };
            return string.Join(" ", parts.Where(value => !string.IsNullOrEmpty(value))).Trim();
        }
    }
}
