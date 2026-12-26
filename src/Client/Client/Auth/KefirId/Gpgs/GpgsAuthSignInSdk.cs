// PORTED_CLASS: Client.Auth.KefirId.Gpgs.GpgsAuthSignInSdk
using System.Collections.Generic;
using Assets.Core.Manager.Gpgs;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using GooglePlayGames;
using GooglePlayGames.BasicApi;

namespace Client.Auth.KefirId.Gpgs
{
    public sealed class GpgsAuthSignInSdk : IGpgsSignInSdk
    {
        private readonly List<AuthScope> _scopes = new List<AuthScope>
        {
            AuthScope.OPEN_ID,
            AuthScope.PROFILE,
        };

        // PORTED_RVA: 0x539d988
        public GpgsAuthSignInSdk()
        {
        }

        // PORTED_RVA: 0x539d270
        // PORTED_RVA: 0x539d450
        // PORTED_RVA: 0x539dae8
        public IAwaiter<IEither<GpgsSignInFailure, GpgsCredential>> SignIn()
        {
            var signedIn = new Awaiter<IEither<GpgsSignInFailure, GpgsCredential>>();
            PlayGamesPlatform.Activate();
            PlayGamesSignIn.ManuallyAuthenticate(status =>
            {
                if (status == SignInStatus.Success)
                {
                    RequestServerSideAccess(signedIn);
                }
                else
                {
                    signedIn.Complete(Failure(string.Format("authentication failed: {0}", status)));
                }
            });
            return signedIn;
        }

        // PORTED_RVA: 0x539d508
        // PORTED_RVA: 0x539d6d0
        // PORTED_RVA: 0x539dbc8
        private void RequestServerSideAccess(Awaiter<IEither<GpgsSignInFailure, GpgsCredential>> signedIn)
        {
            PlayGamesPlatform.Instance.RequestServerSideAccess(true, _scopes, response =>
            {
                signedIn.Complete(Ack(response));
            });
        }

        // PORTED_RVA: 0x539d6d8
        private IEither<GpgsSignInFailure, GpgsCredential> Ack(AuthResponse response)
        {
            string authCode = response.GetAuthCode();
            if (string.IsNullOrEmpty(authCode))
                return Failure("server auth code is empty");
            return Success(new GpgsCredential(authCode, PlayGamesPlatform.Instance.localUser.userName));
        }

        // PORTED_RVA: 0x539d8f0
        private IEither<GpgsSignInFailure, GpgsCredential> Success(GpgsCredential credential)
        {
            return new Right<GpgsSignInFailure, GpgsCredential>(credential);
        }

        // PORTED_RVA: 0x539d458
        private IEither<GpgsSignInFailure, GpgsCredential> Failure(string message)
        {
            return new Left<GpgsSignInFailure, GpgsCredential>(new GpgsSignInFailure(message));
        }
    }
}
