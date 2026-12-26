// PORTED_CLASS: Client.Auth.Session.SessionFlow
using System;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Assets.Core.Manager.BtlConnectManager;
using Client.Auth.Service;
using Client.Auth.Session.Steps;
using Client.Manager.Logging;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Utility.Logger;
using Models.BehaviourStateMachine;

namespace Client.Auth.Session
{
    public sealed class SessionFlow : IDisposable
    {
        private sealed class TickNow : INow
        {
            public double Value;

            // PORTED_RVA: 0x537be74
            public double Get => Value;

            // PORTED_RVA: 0x537a660
            public TickNow()
            {
            }
        }

        private readonly IBtlConnection _btlConnection;
        private readonly StateMachine<SessionPhase, SessionContext> _sm;
        private readonly SessionContext _context = new SessionContext();
        private readonly TickNow _now = new TickNow();
        private readonly int _maxReconnectAttempts;
        private OpenRequest _openRequest;
        private Awaiter<IEither<SessionClosure, SessionOpening>> _attempt;
        private CloseRequest _closeRequest;
        private bool _btlConnectionOpened;
        private string _btlConnectionCloseReason;
        private SessionPhase _reportedPhase;

        // PORTED_RVA: 0x53795dc
        // PORTED_RVA: 0x537968c
        public event Action<SessionClosure> SessionClosed;

        // PORTED_RVA: 0x537973c
        // PORTED_RVA: 0x53797ec
        public event Action<SessionOpening> SessionOpened;

        // PORTED_RVA: 0x537989c
        public SessionPhase Phase => _sm.CurrentStateId;

        // PORTED_RVA: 0x537ab38
        // PORTED_RVA: 0x537ab40
        public SessionIntent StartIntent { get; private set; }

        // PORTED_RVA: 0x537ab48
        public SessionIntent NextIntent => _context.Intent;

        // PORTED_RVA: 0x537ab60
        public TokenFailure TokenFailure => _context.TokenFailure;

        // PORTED_RVA: 0x537ab78
        public TokenAcquired TokenInfo => _context.TokenInfo;

        // PORTED_RVA: 0x537b844
        private bool IsConnectionPhase => Phase == SessionPhase.Connecting || Phase == SessionPhase.Connected;

        // PORTED_RVA: 0x537ba44
        private string IntentName => StartIntent?.GetType().Name ?? "none";

        // PORTED_RVA: 0x53798ec
        // PORTED_RVA: 0x537be7c
        // PORTED_RVA: 0x537bee4
        // PORTED_RVA: 0x537beec
        // PORTED_RVA: 0x537bfc0
        // PORTED_RVA: 0x537c094
        // PORTED_RVA: 0x537c168
        // PORTED_RVA: 0x537c23c
        // PORTED_RVA: 0x537c310
        public SessionFlow(IAuthenticationController authController, GameSession session, IBtlConnection btlConnection, int maxReconnectAttempts)
        {
            _btlConnection = btlConnection;
            _maxReconnectAttempts = maxReconnectAttempts;

            Logger logger = new Logger(new UnityLoggerContext(), "Auth", "SessionFlow");
            _sm = new StateMachine<SessionPhase, SessionContext>("SessionFlow", logger);

            _sm.AddState(SessionPhase.Disconnected)
                .AddStartAction(EnterDisconnected);

            _sm.AddState(SessionPhase.AcquiringToken)
                .AddBehaviour(new AcquireTokenBehaviour(authController))
                .AddCondition(SessionPhase.OpeningRoom, (state, _) => state.GetBehaviour<AcquireTokenBehaviour>().Status == SessionStepStatus.Succeeded)
                .AddCondition(SessionPhase.Disconnected, (state, _) => state.GetBehaviour<AcquireTokenBehaviour>().Status == SessionStepStatus.FailedTerminal);

            _sm.AddState(SessionPhase.OpeningRoom)
                .AddBehaviour(new OpenRoomBehaviour(authController, btlConnection, session))
                .AddCondition(SessionPhase.Connecting, (state, _) => state.GetBehaviour<OpenRoomBehaviour>().Status == SessionStepStatus.Succeeded)
                .AddCondition(SessionPhase.InvalidatingToken, (state, _) => state.GetBehaviour<OpenRoomBehaviour>().Status == SessionStepStatus.FailedRecoverable)
                .AddCondition(SessionPhase.Disconnected, (state, _) => state.GetBehaviour<OpenRoomBehaviour>().Status == SessionStepStatus.FailedTerminal);

            _sm.AddState(SessionPhase.InvalidatingToken)
                .AddBehaviour(new InvalidateTokenBehaviour(authController))
                .AddCondition(SessionPhase.Disconnected, (state, _) => state.GetBehaviour<InvalidateTokenBehaviour>().Status == SessionStepStatus.FailedTerminal);

            _sm.AddState(SessionPhase.Connecting);
            _sm.AddState(SessionPhase.Connected);

            _sm.AddState(SessionPhase.Disconnecting)
                .AddStartAction(CloseBtlConnectionForRequest);

            _sm.SetInitialState(SessionPhase.Disconnected, _context, _now);

            _btlConnection.Closed += OnBtlConnectionClosed;
            _btlConnection.Opened += OnBtlConnectionOpened;
        }

        // PORTED_RVA: 0x537a7c4
        public void Dispose()
        {
            _btlConnection.Closed -= OnBtlConnectionClosed;
            _btlConnection.Opened -= OnBtlConnectionOpened;

            CloseRequest closeRequest = TakeCloseRequest();
            closeRequest?.Complete("disposed");

            CompleteAttempt(new Left<SessionClosure, SessionOpening>(new SessionClosure("disposed", true)));
            CrashlyticsManager.SetKey("auth_phase", "Disposed");
        }

        // PORTED_RVA: 0x537ab90
        public IAwaiter<IEither<SessionClosure, SessionOpening>> Start(SessionIntent intent)
        {
            StartIntent = intent;
            _context.Intent = intent;
            _context.TokenFailure = null;
            _context.TokenInfo = null;
            _openRequest = new OpenRequest(_maxReconnectAttempts);
            CompleteAttempt(new Left<SessionClosure, SessionOpening>(new SessionClosure("manual_close", true)));
            _attempt = new Awaiter<IEither<SessionClosure, SessionOpening>>();
            return _attempt;
        }

        // PORTED_RVA: 0x53734f0
        public IAwaiter<string> Close(string reason)
        {
            if (_closeRequest == null)
                _closeRequest = new CloseRequest(reason);
            return _closeRequest.Awaiter;
        }

        // PORTED_RVA: 0x537ad6c
        private void OnBtlConnectionClosed(string reason)
        {
            _btlConnectionCloseReason = reason;
        }

        // PORTED_RVA: 0x537ad74
        private void OnBtlConnectionOpened()
        {
            _btlConnectionOpened = true;
        }

        // PORTED_RVA: 0x537ad80
        public void Update(float now)
        {
            _now.Value = now;
            ProcessCloseRequest(now);
            ProcessOpenRequest();
            ProcessBtlConnectionLoss();
            ProcessBtlConnectionOpened();
            ProcessCloseTimeout(now);
            ReportPhase();
            UpdateStateMachine();
        }

        // PORTED_RVA: 0x537ade8
        private void ProcessCloseRequest(float now)
        {
            if (_closeRequest == null || Phase == SessionPhase.Disconnecting)
                return;

            if (IsConnectionPhase)
            {
                _closeRequest.BeginClosing(now);
                _sm.SetState(SessionPhase.Disconnecting, _context, _now);
                return;
            }

            CloseSession(_closeRequest.Reason, true);
        }

        // PORTED_RVA: 0x537aec0
        private void ProcessOpenRequest()
        {
            if (_openRequest == null || !_openRequest.IsPending || Phase == SessionPhase.Disconnecting)
                return;

            _openRequest.BeginAttempt();
            CloseBtlConnection("manual_close");
            _sm.SetState(SessionPhase.AcquiringToken, _context, _now);
        }

        // PORTED_RVA: 0x537af70
        private void ProcessBtlConnectionLoss()
        {
            string reason = _btlConnectionCloseReason;
            if (reason == null)
                return;

            if (Phase == SessionPhase.Disconnecting)
            {
                CloseSession(reason, true);
                return;
            }

            if (!IsConnectionPhase)
                return;

            if (_openRequest == null)
                _openRequest = new OpenRequest(_maxReconnectAttempts);

            if (reason != "manual_close" && _openRequest.CanReconnect)
            {
                _openRequest.BeginReconnect();
                CrashlyticsManager.LogCustom(string.Format("[session] Reconnect {0}/{1} after {2}", _openRequest.Reconnects, _maxReconnectAttempts, reason));
                _sm.SetState(SessionPhase.AcquiringToken, _context, _now);
                return;
            }

            if (reason != "manual_close")
            {
                string message = string.Format("[SessionFlow] Reconnect budget of {0} attempts exhausted after {1}", _maxReconnectAttempts, reason);
                CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
            }

            _openRequest = null;
            CloseSession(reason, false);
        }

        // PORTED_RVA: 0x537b288
        private void ProcessBtlConnectionOpened()
        {
            if (!_btlConnectionOpened || Phase != SessionPhase.Connecting)
                return;

            _sm.SetState(SessionPhase.Connected, _context, _now);
            _openRequest = null;
            TokenAcquired tokenInfo = _context.TokenInfo;
            SessionOpening opening = new SessionOpening(StartIntent, tokenInfo.Source, tokenInfo.NewAccount);
            CrashlyticsManager.LogCustom(string.Format("[session] Opened intent={0} source={1} new_account={2}", IntentName, opening.Source, opening.NewAccount));
            SessionOpened?.Invoke(opening);
            CompleteAttempt(new Right<SessionClosure, SessionOpening>(opening));
        }

        // PORTED_RVA: 0x537b7d0
        private void UpdateStateMachine()
        {
            _btlConnectionCloseReason = null;
            _btlConnectionOpened = false;
            _sm.Update(_context, _now);
            ReportPhase();
        }

        // PORTED_RVA: 0x537b4a0
        private void ProcessCloseTimeout(float now)
        {
            if (Phase != SessionPhase.Disconnecting)
                return;

            if (!_closeRequest.IsExpired(now))
                return;

            CrashlyticsManager.LogException(new FirstCustomException("[SessionFlow] Session close timed out, forcing close_timeout", new StackTrace().ToString()));
            _btlConnection.CloseNow("close_timeout");
            CloseSession("close_timeout", true);
        }

        // PORTED_RVA: 0x537b678
        private void ReportPhase()
        {
            if (Phase != _reportedPhase)
            {
                CrashlyticsManager.LogCustom(string.Format("[session] Phase {0}->{1}", _reportedPhase, Phase));
                CrashlyticsManager.SetKey("auth_phase", Phase.ToString());
                _reportedPhase = Phase;
            }
        }

        // PORTED_RVA: 0x537b860
        private void CloseSession(string reason, bool requested)
        {
            CloseBtlConnection(reason);
            _context.Closure = new SessionClosure(reason, requested);
            _sm.SetState(SessionPhase.Disconnected, _context, _now);
        }

        // PORTED_RVA: 0x537bab4
        private void EnterDisconnected()
        {
            ReportPhase();
            if (_openRequest != null && !_openRequest.IsPending)
                _openRequest = null;

            SessionClosure closure = _context.Closure;
            if (closure == null)
                return;

            _context.Closure = null;
            CrashlyticsManager.LogCustom(string.Format("[session] Closed reason={0} requested={1} intent={2}", closure.Reason, closure.Requested, IntentName));
            CrashlyticsManager.SetKey("auth_last_reason", closure.Reason);

            if (closure.Reason == AuthReasons.SignInRequiredBanned || closure.Reason == "account_deleted")
            {
                CrashlyticsManager.LogException(new FirstCustomException("[SessionFlow] Session closed as " + closure.Reason + ", player is signed out", new StackTrace().ToString()));
            }

            CloseRequest closeRequest = closure.Requested ? TakeCloseRequest() : null;
            SessionClosed?.Invoke(closure);
            CompleteAttempt(new Left<SessionClosure, SessionOpening>(closure));
            closeRequest?.Complete(closure.Reason);
        }

        // PORTED_RVA: 0x537aac4
        private void CompleteAttempt(IEither<SessionClosure, SessionOpening> outcome)
        {
            Awaiter<IEither<SessionClosure, SessionOpening>> attempt = _attempt;
            _attempt = null;
            attempt?.Complete(outcome);
        }

        // PORTED_RVA: 0x537aaa4
        private CloseRequest TakeCloseRequest()
        {
            CloseRequest request = _closeRequest;
            _closeRequest = null;
            return request;
        }

        // PORTED_RVA: 0x537bdc0
        private void CloseBtlConnectionForRequest()
        {
            _btlConnection.Close(_closeRequest.Reason);
        }

        // PORTED_RVA: 0x537b92c
        private void CloseBtlConnection(string reason)
        {
            if (IsConnectionPhase)
                _btlConnection.Close(reason);
        }
    }
}
