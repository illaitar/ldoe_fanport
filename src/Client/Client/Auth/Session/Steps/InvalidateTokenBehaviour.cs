// PORTED_CLASS: Client.Auth.Session.Steps.InvalidateTokenBehaviour
using System;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Client.Auth.Service;
using Framework.Async.Awaiter;

namespace Client.Auth.Session.Steps
{
    public sealed class InvalidateTokenBehaviour : SessionStepBehaviour<bool>
    {
        private readonly IAuthenticationController _authController;

        // PORTED_RVA: 0x537a760
        public InvalidateTokenBehaviour(IAuthenticationController authController)
        {
            _authController = authController;
        }

        // PORTED_RVA: 0x537e538
        protected override IAwaiter<bool> StartRequest(SessionContext context)
        {
            return _authController.InvalidateToken();
        }

        // PORTED_RVA: 0x537e5dc
        protected override SessionStepStatus OnResult(SessionContext context, bool dropped)
        {
            CrashlyticsManager.LogCustom(string.Format("[auth] Token invalidated dropped={0}", dropped));
            return Resolve(context);
        }

        // PORTED_RVA: 0x537e748
        protected override SessionStepStatus OnException(SessionContext context, Exception exception)
        {
            CrashlyticsManager.LogCustom("[auth] Token invalidation exception " + exception.GetType().Name);
            string stackTrace = FirstCustomException.StackTraceOf(exception);
            CrashlyticsManager.LogException(new FirstCustomException("[SessionFlow] Auth token invalidation crashed", stackTrace));
            return Resolve(context);
        }

        // PORTED_RVA: 0x537e6a4
        private static SessionStepStatus Resolve(SessionContext context)
        {
            string reason = AuthReasons.SignInRequiredFor(context.RoomFailure?.Reason);
            context.Closure = new SessionClosure(reason, false);
            return SessionStepStatus.FailedTerminal;
        }
    }
}
