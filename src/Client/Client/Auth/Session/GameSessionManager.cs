// PORTED_CLASS: Client.Auth.Session.GameSessionManager
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Core.Any;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.BtlConnectManager;
using Client.Auth.Service;
using Client.Auth.Storage.UidAuth;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Legacy.Core.Value;
using UnityEngine;
using Utils;

namespace Client.Auth.Session
{
    public class GameSessionManager : IGameSessionManager, IGameSessionSource, IDisposable
    {
        public const string SignInRequiredKey = "auth_sign_in_required";

        private IBtlConnection _btlConnection;
        private IAuthenticationController _authController;
        private IUidAuthStore _uidAuthStore;
        private SessionFlow _session;
        private readonly GameSession _currentSession = new GameSession();
        private bool _initialized;
        private SimpleCancellationToken _identityScope = new SimpleCancellationToken();

        // PORTED_RVA: 0x536e744
        // PORTED_RVA: 0x536e7f4
        public event Action<IGameSession> SessionOpened;

        // PORTED_RVA: 0x536e8a4
        // PORTED_RVA: 0x536e954
        public event Action<IGameSession> SessionClosed;

        // PORTED_RVA: 0x536ea04
        // PORTED_RVA: 0x536eaa0
        public event Action IdentityCleared;

        // PORTED_RVA: 0x536eb3c
        // PORTED_RVA: 0x536ebd8
        public event Action Linked;

        // PORTED_RVA: 0x536e690
        public string UidSocket => _currentSession.Identity.Uid;

        // PORTED_RVA: 0x536e6b4
        public IGameSession CurrentSession => _currentSession;

        // PORTED_RVA: 0x536e6bc
        // PORTED_RVA: 0x536e6c4
        public SessionIntent.LegacyPair PendingLegacyPair { get; private set; }

        // PORTED_RVA: 0x536e6cc
        private static bool SignInRequired => LdoePlayerPrefs.GetInt(SignInRequiredKey, 0) == 1;

        // PORTED_RVA: 0x536fee0
        public GameSessionManager()
        {
        }

        // PORTED_RVA: 0x536ec74
        public void Initialize(
            IAuthenticationController authController,
            IBtlConnection btlConnection,
            IUidAuthStore uidAuthStore,
            int httpMaxCount)
        {
            SessionFlow oldSession = _session;
            _authController = authController;
            _btlConnection = btlConnection;
            _uidAuthStore = uidAuthStore;

            _session = new SessionFlow(_authController, _currentSession, _btlConnection, httpMaxCount);
            _session.SessionClosed += OnSessionClosed;
            _session.SessionOpened += OnSessionOpened;

            DisposeSession(oldSession);
            ResetKefirIdLink();
            _initialized = true;
        }

        // PORTED_RVA: 0x536ef5c
        public void Update()
        {
            Update(Time.realtimeSinceStartup);
        }

        // PORTED_RVA: 0x536ef78
        public void Update(float now)
        {
            _authController?.Update(now);
            _session?.Update(now);
        }

        // PORTED_RVA: 0x536f04c
        public IAwaiter<IEither<SessionClosure, SessionOpening>> Start(SessionIntent intent)
        {
            if (intent is SessionIntent.Launch launch)
            {
                intent = ResolveLaunchIntent(launch.Saved);
            }

            ResetKefirIdLink();
            return BeginAttempt(intent);
        }

        // PORTED_RVA: 0x536f220
        public IAwaiter<IEither<SessionClosure, SessionOpening>> Retry()
        {
            SessionIntent intent = _session?.NextIntent ?? new SessionIntent.Auto();
            return BeginAttempt(intent);
        }

        // PORTED_RVA: 0x536f294
        // PORTED_RVA: 0x5372ef0
        public async IAwaiter<IEither<SessionClosure, SessionOpening>> Restart(SessionIntent intent)
        {
            ClearIdentity();
            await _session.Close("manual_close");
            IdentityCleared?.Invoke();
            return await BeginAttempt(intent);
        }

        // PORTED_RVA: 0x536f37c
        // PORTED_RVA: 0x536ff90
        public IAwaiter<IGameSession> WaitForOpen()
        {
            Awaiter<IGameSession> awaiter = new Awaiter<IGameSession>();
            Action<IGameSession> handler = null;
            handler = session =>
            {
                SessionOpened -= handler;
                awaiter.Complete(session);
            };
            SessionOpened += handler;
            return awaiter;
        }

        // PORTED_RVA: 0x536f4c8
        // PORTED_RVA: 0x53717ac
        public async IAwaiter<Unit> Logout()
        {
            RequireSignIn();
            bool tokenDropped = await _authController.InvalidateToken();
            await _uidAuthStore.DeleteUidAuth();
            CrashlyticsManager.LogCustom(string.Format("[auth] Logout: token dropped = {0}", tokenDropped));
            return Unit.unit;
        }

        // PORTED_RVA: 0x536f0c0
        private SessionIntent ResolveLaunchIntent(SessionIntent saved)
        {
            if (SignInRequired)
            {
                return new SessionIntent.SignIn(AuthReasons.SignInRequired);
            }

            return saved;
        }

        // PORTED_RVA: 0x536f594
        private void RequireSignIn()
        {
            LdoePlayerPrefs.SetInt(SignInRequiredKey, 1);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x536f608
        // PORTED_RVA: 0x5370954
        public async IAwaiter<IEither<LinkFailure, Unit>> LinkKefirId(string jwt)
        {
            CrashlyticsManager.LogCustom("[link] Kefir ID link started");
            IEither<LinkFailure, Unit> linkResult = await _authController.Link(_currentSession.AuthToken, jwt);
            if (linkResult.IsLeft)
            {
                string status = linkResult.AsLeft.Conflict ? "conflict" : "failed";
                CrashlyticsManager.LogCustom("[link] Kefir ID link " + status + " reason=" + linkResult.AsLeft.Reason);
                return linkResult;
            }

            CrashlyticsManager.LogCustom("[link] Kefir ID link completed");
            SimpleCancellationToken scope = _identityScope;
            IEither<AuthFailure, string> linkedResult = await _authController.GetLinkedKefirId(_currentSession.AuthToken);
            if (scope.IsCancelled)
            {
                CrashlyticsManager.LogCustom("[link] Kefir ID link state discarded: identity changed");
                return new Left<LinkFailure, Unit>(new LinkFailure(AuthReasons.SignInRequired, false));
            }

            if (linkedResult.IsLeft)
            {
                CrashlyticsManager.LogCustom("[link] Kefir ID link state after link failed reason=" + linkedResult.AsLeft.Reason);
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[GameSession] Kefir ID link state unavailable right after a successful link",
                    new StackTrace().ToString()));
                return new Left<LinkFailure, Unit>(new LinkFailure(linkedResult.AsLeft.Reason, false));
            }

            _currentSession.SetKefirId(linkedResult.AsRight);
            Linked?.Invoke();
            return linkResult;
        }

        // PORTED_RVA: 0x536f6f4
        public IAwaiter<IEither<AuthFailure, string>> GetForwardToken()
        {
            return _authController.GetForwardToken(_currentSession.AuthToken);
        }

        // PORTED_RVA: 0x536f7a8
        public IAwaiter<bool> InvalidateToken()
        {
            return _authController.InvalidateToken();
        }

        // PORTED_RVA: 0x536f84c
        public IAwaiter<IEither<AuthFailure, string>> GetLinkedKefirId()
        {
            return _authController.GetLinkedKefirId(_currentSession.AuthToken);
        }

        // PORTED_RVA: 0x536ee3c
        private void DisposeSession(SessionFlow session)
        {
            if (session == null)
            {
                return;
            }

            session.SessionClosed -= OnSessionClosed;
            session.SessionOpened -= OnSessionOpened;
            session.Dispose();
        }

        // PORTED_RVA: 0x536f138
        // PORTED_RVA: 0x536fff8
        // PORTED_RVA: 0x536ff88
        private async IAwaiter<IEither<SessionClosure, SessionOpening>> BeginAttempt(SessionIntent intent)
        {
            await AsyncExtensions.WaitForConditionAsync(() => _initialized);
            if (intent is SessionIntent.LegacyPair pair)
            {
                await PersistLegacyPair(pair);
            }

            IEither<SessionClosure, SessionOpening> result = await _session.Start(intent);
            if (result.IsRight)
            {
                ClearSignInRequirement();
            }

            return result;
        }

        // PORTED_RVA: 0x536f900
        private void ClearSignInRequirement()
        {
            if (!SignInRequired)
            {
                return;
            }

            LdoePlayerPrefs.DeleteKey(SignInRequiredKey);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x536f978
        private void OnSessionClosed(SessionClosure closure)
        {
            if (PendingLegacyPair != null
                && _session.StartIntent is SessionIntent.LegacyPair
                && _session.TokenFailure != null
                && _session.TokenFailure.IntentRejected)
            {
                CrashlyticsManager.LogCustom("[auth] Rejected legacy pair dismissed reason=" + _session.TokenFailure.Reason);
                PendingLegacyPair = null;
            }

            _currentSession.Close(closure);
            SessionClosed?.Invoke(_currentSession);
        }

        // PORTED_RVA: 0x536fad8
        private void OnSessionOpened(SessionOpening opening)
        {
            PendingLegacyPair = null;
            _currentSession.Open(opening, _session.TokenInfo.Token);
            SessionOpened?.Invoke(_currentSession);
            RefreshKefirIdLink();
        }

        // PORTED_RVA: 0x536fbfc
        private void ClearIdentity()
        {
            RenewIdentityScope();
            PendingLegacyPair = null;
            _currentSession.ClearIdentity();
        }

        // PORTED_RVA: 0x536fc2c
        private void RenewIdentityScope()
        {
            _identityScope.Cancel();
            _identityScope = new SimpleCancellationToken();
        }

        // PORTED_RVA: 0x536ef38
        private void ResetKefirIdLink()
        {
            RenewIdentityScope();
            _currentSession.SetKefirId(null);
        }

        // PORTED_RVA: 0x536fb58
        // PORTED_RVA: 0x5372814
        private async void RefreshKefirIdLink()
        {
            try
            {
                SimpleCancellationToken scope = _identityScope;
                IEither<AuthFailure, string> result = await _authController.GetLinkedKefirId(_currentSession.AuthToken);
                if (scope.IsCancelled)
                {
                    return;
                }

                if (result.IsRight)
                {
                    _currentSession.SetKefirId(result.AsRight);
                }
                else if (result.AsLeft.Reason == "database.user_not_found")
                {
                    _currentSession.SetKefirId(null);
                }
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[GameSession] Kefir ID link state refresh crashed",
                    FirstCustomException.StackTraceOf(ex)));
            }
        }

        // PORTED_RVA: 0x536fca0
        // PORTED_RVA: 0x5371f30
        private async IAwaiter<Unit> PersistLegacyPair(SessionIntent.LegacyPair pair)
        {
            if (PendingLegacyPair != null && PendingLegacyPair.Uid == pair.Uid)
            {
                return Unit.unit;
            }

            _currentSession.SetUid(pair.Uid);
            PendingLegacyPair = pair;

            List<IValue> values = new List<IValue>
            {
                new StringValue(pair.Uid),
                pair.Auth
            };
            ListValue listValue = new ListValue(values);
            var saveResult = await _uidAuthStore.SaveUidAuth(listValue);
            if (saveResult.IsLeft)
            {
                CrashlyticsManager.LogCustom(string.Format("[auth] Legacy pair persist failed: {0}", saveResult.AsLeft));
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[GameSession] Legacy pair persist to storage failed",
                    new StackTrace().ToString()));
            }
            else
            {
                CrashlyticsManager.LogCustom("[auth] Legacy pair persisted");
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x536fd88
        public void Dispose()
        {
            _session?.Dispose();
            _session = null;
            if (_currentSession.IsActive)
            {
                _currentSession.Close(new SessionClosure("disposed", true));
            }

            _btlConnection?.Close("manual_close");
        }
    }
}
