// PORTED_CLASS: Client.Auth.Service.AuthenticationController
using System;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Client.Auth.Analytics;
using Client.Auth.Credentials;
using Client.Auth.Session;
using Client.Auth.Storage;
using Client.Auth.Storage.UidAuth;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Response;
using Framework.Http.Protocol;
using Framework.Legacy.Core.Value;

namespace Client.Auth.Service
{
    public sealed class AuthenticationController : IAuthenticationController
    {
        private readonly IAuthService _authService;
        private readonly RetryingAuthTokenStore _store;
        private readonly IUidAuthStore _legacyPairs;
        private readonly Func<string> _deviceId;
        private readonly IAuthAnalytics _analytics;
        private bool _legacyPairInStore;
        private bool _dropLegacyPairOnPersist;

        // PORTED_RVA: 0x537fd9c
        // PORTED_RVA: 0x537fe90
        // PORTED_RVA: 0x5380c94
        public AuthenticationController(IAuthService authService, IAuthTokenStore store, IUidAuthStore legacyPairs, string deviceId, IAuthAnalytics analytics = null)
            : this(authService, store, legacyPairs, () => deviceId, analytics)
        {
        }

        // PORTED_RVA: 0x537fe98
        public AuthenticationController(IAuthService authService, IAuthTokenStore store, IUidAuthStore legacyPairs, Func<string> deviceId, IAuthAnalytics analytics = null)
        {
            _authService = authService;
            _store = new RetryingAuthTokenStore(store);
            _legacyPairs = legacyPairs;
            _deviceId = deviceId;
            _analytics = analytics ?? EmptyAuthAnalytics.Instance;
            _store.TokenPersisted += OnTokenPersisted;
        }

        // PORTED_RVA: 0x537ffe4
        public void Update(float now)
        {
            _store.Update(now);
        }

        // PORTED_RVA: 0x537fffc
        // PORTED_RVA: 0x53832b4
        // PORTED_RVA: 0x53837cc
        public async IAwaiter<IEither<TokenFailure, TokenAcquired>> GetToken(SessionIntent intent)
        {
            if (intent is SessionIntent.LegacyPair)
                _legacyPairInStore = true;

            IEither<TokenFailure, TokenAcquired> result = await Acquire(intent);
            if (result.IsRight && _legacyPairInStore)
            {
                if (result.AsRight.Stored)
                {
                    DropLegacyPair();
                }
                else
                {
                    _dropLegacyPairOnPersist = true;
                    CrashlyticsManager.LogCustom("[auth] Legacy pair kept: waiting for the auth token to persist");
                }
            }
            return result;
        }

        // PORTED_RVA: 0x53800e4
        // PORTED_RVA: 0x5380c9c
        // PORTED_RVA: 0x5381a7c
        private async IAwaiter<IEither<TokenFailure, TokenAcquired>> Acquire(SessionIntent intent)
        {
            if (intent is SessionIntent.KefirId kefirId)
            {
                CrashlyticsManager.LogCustom("[auth] Token path=kefir_id");
                return await Login(kefirId.Jwt);
            }

            IEither<AuthTokenStoreFailure, string> stored = await _store.Get();
            if (stored.IsLeft && !(intent is SessionIntent.SignIn))
                return Fail(AuthReasons.TokenStoreUnavailable);

            if (stored.IsRight && stored.AsRight != null)
            {
                string message = intent is SessionIntent.LegacyPair
                    ? "[auth] Token path=store, legacy pair skipped: token already in store"
                    : "[auth] Token path=store";
                CrashlyticsManager.LogCustom(message);
                return Ok(new TokenAcquired(stored.AsRight, TokenSource.Store, false, true));
            }

            if (intent is SessionIntent.LegacyPair legacyPair)
            {
                CrashlyticsManager.LogCustom("[auth] Token path=legacy_pair");
                return await LoginLegacy(legacyPair.Uid, legacyPair.Auth);
            }

            if (intent is SessionIntent.SignIn signIn)
            {
                CrashlyticsManager.LogCustom("[auth] Token path=guest_withheld reason=" + signIn.Reason);
                return Fail(signIn.Reason, true);
            }

            CrashlyticsManager.LogCustom("[auth] Token path=guest");
            return await Guest();
        }

        // PORTED_RVA: 0x53801cc
        // PORTED_RVA: 0x53869c8
        // PORTED_RVA: 0x5387264
        public async IAwaiter<IEither<RoomFailure, GameResponse>> OpenRoom(string token)
        {
            IEither<ProtocolError<GameError>, GameResponse> response = await _authService.Game(token);
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                ReportUnexpected("game", failure, response.AsLeft);
                return new Left<RoomFailure, GameResponse>(new RoomFailure(failure.Reason, !failure.Transport));
            }
            return new Right<RoomFailure, GameResponse>(response.AsRight);
        }

        // PORTED_RVA: 0x53802b4
        // PORTED_RVA: 0x5384380
        // PORTED_RVA: 0x5384700
        public async IAwaiter<bool> InvalidateToken()
        {
            return await _store.Delete();
        }

        // PORTED_RVA: 0x538037c
        // PORTED_RVA: 0x5384758
        // PORTED_RVA: 0x5385140
        public async IAwaiter<IEither<LinkFailure, Unit>> Link(string token, string jwt)
        {
            if (string.IsNullOrEmpty(token))
            {
                CrashlyticsManager.LogException(new FirstCustomException("[Controller] Kefir ID link requested without a session auth token", new StackTrace().ToString()));
                return new Left<LinkFailure, Unit>(new LinkFailure(AuthReasons.SignInRequired));
            }

            IEither<ProtocolError<LinkError>, Unit> response = await _authService.Link(token, jwt);
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                bool conflict = failure.Reason == AuthReasons.LinkConflict;
                ReportUnexpected("link", failure, response.AsLeft);
                return new Left<LinkFailure, Unit>(new LinkFailure(failure.Reason, conflict));
            }
            return new Right<LinkFailure, Unit>(Unit.unit);
        }

        // PORTED_RVA: 0x5380478
        // PORTED_RVA: 0x53829f8
        // PORTED_RVA: 0x538325c
        public async IAwaiter<IEither<AuthFailure, string>> GetLinkedKefirId(string token)
        {
            if (string.IsNullOrEmpty(token))
                return new Left<AuthFailure, string>(new AuthFailure(AuthReasons.SignInRequired, false));

            IEither<ProtocolError<GetLinkError>, LinkResponse> response = await _authService.GetLink(token);
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                if (failure.Reason == AuthReasons.UserNotFound)
                {
                }
                ReportUnexpected("get_link", failure, response.AsLeft);
                return new Left<AuthFailure, string>(failure);
            }
            return new Right<AuthFailure, string>(response.AsRight.KefirId);
        }

        // PORTED_RVA: 0x5380560
        // PORTED_RVA: 0x5382110
        // PORTED_RVA: 0x53829a0
        public async IAwaiter<IEither<AuthFailure, string>> GetForwardToken(string token)
        {
            if (string.IsNullOrEmpty(token))
                return new Left<AuthFailure, string>(new AuthFailure(AuthReasons.SignInRequired, false));

            IEither<ProtocolError<ForwardTokenError>, ForwardTokenResponse> response = await _authService.ForwardToken(token);
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                ReportUnexpected("forward_token", failure, response.AsLeft);
                return new Left<AuthFailure, string>(failure);
            }
            return new Right<AuthFailure, string>(response.AsRight.Token);
        }

        // PORTED_RVA: 0x5380648
        // PORTED_RVA: 0x5383824
        // PORTED_RVA: 0x5384328
        private async IAwaiter<IEither<TokenFailure, TokenAcquired>> Guest()
        {
            IEither<ProtocolError<GuestError>, GuestResponse> response = await _authService.Guest(_deviceId());
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                ReportUnexpected("guest", failure, response.AsLeft);
                return Fail(failure.Reason);
            }

            string authToken = response.AsRight.AuthToken;
            bool stored = await SaveToken(authToken);
            return Ok(new TokenAcquired(authToken, TokenSource.Guest, response.AsRight.NewUser, stored));
        }

        // PORTED_RVA: 0x5380714
        // PORTED_RVA: 0x5385198
        // PORTED_RVA: 0x5385d1c
        private async IAwaiter<IEither<TokenFailure, TokenAcquired>> Login(string jwt)
        {
            IEither<ProtocolError<LoginError>, LoginResponse> response = await _authService.Login(jwt);
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                ReportUnexpected("login", failure, response.AsLeft);
                if (!failure.Transport)
                    return Fail(AuthReasons.SignInRequired, true);
                return Fail(failure.Reason);
            }

            string authToken = response.AsRight.AuthToken;
            bool stored = await SaveToken(authToken);
            return Ok(new TokenAcquired(authToken, TokenSource.KefirId, response.AsRight.NewUser, stored));
        }

        // PORTED_RVA: 0x5380800
        // PORTED_RVA: 0x5385d74
        // PORTED_RVA: 0x5386970
        private async IAwaiter<IEither<TokenFailure, TokenAcquired>> LoginLegacy(string uid, IValue auth)
        {
            LegacyCredentials credentials = new LegacyCredentials(uid, SocketAuthCodec.Encode(auth));
            IEither<ProtocolError<LegacyError>, LegacyResponse> response = await _authService.LoginLegacy(credentials, _deviceId());
            if (response.IsLeft)
            {
                AuthFailure failure = GhkFailures.Of(response.AsLeft);
                ReportUnexpected("legacy", failure, response.AsLeft);
                if (!failure.Transport)
                    return Fail(AuthReasons.SignInRequiredFor(failure.Reason), true);
                return Fail(failure.Reason);
            }

            _analytics.TrackLegacyLogin(uid);
            string authToken = response.AsRight.AuthToken;
            bool stored = await SaveToken(authToken);
            return Ok(new TokenAcquired(authToken, TokenSource.LegacyPair, false, stored));
        }

        // PORTED_RVA: 0x5380900
        private void OnTokenPersisted()
        {
            if (!_dropLegacyPairOnPersist)
                return;
            CrashlyticsManager.LogCustom("[auth] Auth token persisted on retry, dropping legacy pair");
            _dropLegacyPairOnPersist = false;
            DropLegacyPair();
        }

        // PORTED_RVA: 0x538098c
        // PORTED_RVA: 0x5381ad4
        // PORTED_RVA: 0x5382104
        private async void DropLegacyPair()
        {
            _legacyPairInStore = false;
            _dropLegacyPairOnPersist = false;
            try
            {
                Framework.Legacy.Core.Either.IEither<IValue, IValue> result = await _legacyPairs.DeleteUidAuth();
                if (result.IsLeft)
                    CrashlyticsManager.LogCustom(string.Format("[auth] Legacy pair removal failed: {0}", result.AsLeft));
                else
                    CrashlyticsManager.LogCustom("[auth] Legacy pair removed");
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogCustom("[auth] Legacy pair removal threw");
                string stackTrace = FirstCustomException.StackTraceOf(ex);
                CrashlyticsManager.LogException(new FirstCustomException("[Controller] Legacy pair removal threw", stackTrace));
            }
        }

        // PORTED_RVA: 0x5380a34
        // PORTED_RVA: 0x53872bc
        // PORTED_RVA: 0x5387640
        private async IAwaiter<bool> SaveToken(string token)
        {
            return await _store.Save(token);
        }

        // PORTED_RVA: 0x6572e94
        private static void ReportUnexpected<T>(string operation, AuthFailure failure, ProtocolError<T> error)
        {
            if (!AuthReasons.IsUnexpected(failure.Reason))
                return;

            CrashlyticsManager.LogCustom(string.Concat(new string[]
            {
                "[auth] Unexpected ",
                operation,
                " rejection reason=",
                failure.Reason,
                " detail=",
                AuthReasons.Detail(error)
            }));
            CrashlyticsManager.LogException(new FirstCustomException("[Controller] Unexpected GHK " + operation + " rejection", new StackTrace().ToString()));
        }

        // PORTED_RVA: 0x5380b1c
        private static IEither<TokenFailure, TokenAcquired> Ok(TokenAcquired acquired)
        {
            return new Right<TokenFailure, TokenAcquired>(acquired);
        }

        // PORTED_RVA: 0x5380b94
        private static IEither<TokenFailure, TokenAcquired> Fail(string reason, bool intentRejected = false)
        {
            return new Left<TokenFailure, TokenAcquired>(new TokenFailure(reason, intentRejected));
        }
    }
}
