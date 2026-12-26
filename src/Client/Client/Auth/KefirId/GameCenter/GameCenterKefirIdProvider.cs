// PORTED_CLASS: Client.Auth.KefirId.GameCenter.GameCenterKefirIdProvider
using System;
using Assets.Core.Extensions;
using Client.Auth.KefirId.Contract;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;

namespace Client.Auth.KefirId.GameCenter
{
    public sealed class GameCenterKefirIdProvider : IKefirIdProvider
    {
        private readonly IGameCenterSdk _sdk;
        private readonly IKefirIdTokenClient _tokenClient;
        private readonly TimeSpan _signatureTimeout;

        // PORTED_RVA: 0x539f780
        public GameCenterKefirIdProvider(IGameCenterSdk sdk, IKefirIdTokenClient tokenClient, TimeSpan signatureTimeout)
        {
            _sdk = sdk;
            _tokenClient = tokenClient;
            _signatureTimeout = signatureTimeout;
        }

        // PORTED_RVA: 0x539f7d8
        // PORTED_RVA: 0x53a0ab4
        // PORTED_RVA: 0x53a1d44
        public async IAwaiter<IEither<SignInFailure, string>> LogIn()
        {
            var authResult = await EnsureAuthenticated();
            if (authResult.IsLeft)
                return new Left<SignInFailure, string>(authResult.AsLeft);

            GameCenterPlayer player = _sdk.Player;
            var legacyResult = await CollectLegacyPacket(player);
            if (legacyResult.IsLeft)
                return new Left<SignInFailure, string>(legacyResult.AsLeft);

            if (!player.ScopedIdsArePersistent)
            {
                var legacyCreds = new GameCenterLegacyCredentials(legacyResult.AsRight, null);
                return await _tokenClient.LoginAppleGameCenterLegacy(legacyCreds, player.DisplayName ?? string.Empty);
            }

            GameCenterTeamPacket team = await TryCollectTeamPacket(player);
            var credentials = new GameCenterLegacyCredentials(legacyResult.AsRight, team);
            return await _tokenClient.LoginAppleGameCenterLegacy(credentials, player.DisplayName ?? string.Empty);
        }

        // PORTED_RVA: 0x539f8a4
        // PORTED_RVA: 0x53a03a8
        // PORTED_RVA: 0x53a0a5c
        private async IAwaiter<IEither<SignInFailure, Unit>> EnsureAuthenticated()
        {
            if (_sdk.Authenticated)
                return new Right<SignInFailure, Unit>(Unit.unit);

            var result = await _sdk.Authenticate();
            if (result.IsRight)
                return new Right<SignInFailure, Unit>(Unit.unit);

            GameCenterAuthFailure failure = result.AsLeft;
            SignInFailure mapped = failure.CancelledByPlayer
                ? (SignInFailure)new SignInFailure.Cancelled()
                : new SignInFailure.SdkError(failure.Message);
            return new Left<SignInFailure, Unit>(mapped);
        }

        // PORTED_RVA: 0x539f96c
        // PORTED_RVA: 0x539fb3c
        // PORTED_RVA: 0x53a0350
        private async IAwaiter<IEither<SignInFailure, GameCenterLegacyPacket>> CollectLegacyPacket(GameCenterPlayer player)
        {
            var timed = await _sdk.GenerateLegacySignature().WithTimeout(_signatureTimeout);
            if (timed.IsLeft)
                return new Left<SignInFailure, GameCenterLegacyPacket>(new SignInFailure.Timeout());

            var sigResult = timed.AsRight;
            if (sigResult.IsLeft)
                return new Left<SignInFailure, GameCenterLegacyPacket>(new SignInFailure.SdkError(sigResult.AsLeft));

            GameCenterSignature sig = sigResult.AsRight;
            return new Right<SignInFailure, GameCenterLegacyPacket>(
                new GameCenterLegacyPacket(player.PlayerId, sig.Signature, sig.Salt, sig.Timestamp, sig.PublicKeyUrl));
        }

        // PORTED_RVA: 0x539fa54
        // PORTED_RVA: 0x53a1d9c
        // PORTED_RVA: 0x53a247c
        private async IAwaiter<GameCenterTeamPacket> TryCollectTeamPacket(GameCenterPlayer player)
        {
            if (string.IsNullOrEmpty(player.TeamPlayerId))
                return null;

            var timed = await _sdk.FetchTeamSignature().WithTimeout(_signatureTimeout);
            if (timed.IsLeft)
                return null;

            var sigResult = timed.AsRight;
            if (sigResult.IsLeft)
                return null;

            GameCenterSignature sig = sigResult.AsRight;
            return new GameCenterTeamPacket(player.TeamPlayerId, sig.Signature, sig.Salt, sig.Timestamp, sig.PublicKeyUrl);
        }
    }
}
