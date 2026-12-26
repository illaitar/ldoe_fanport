// PORTED_CLASS: Client.Auth.Session.Steps.AcquireTokenBehaviour
using System;
using Assets.Core.Manager;
using Client.Auth.Service;
using Framework.Async.Awaiter;
using Framework.Core.Either;

namespace Client.Auth.Session.Steps
{
    public sealed class AcquireTokenBehaviour : SessionStepBehaviour<IEither<TokenFailure, TokenAcquired>>
    {
        private readonly IAuthenticationController _authController;

        // PORTED_RVA: 0x537a668
        public AcquireTokenBehaviour(IAuthenticationController authController)
        {
            _authController = authController;
        }

        // PORTED_RVA: 0x537ddc8
        protected override IAwaiter<IEither<TokenFailure, TokenAcquired>> StartRequest(SessionContext context)
        {
            if (context.TokenInfo != null)
            {
                Awaiter<IEither<TokenFailure, TokenAcquired>> awaiter = new Awaiter<IEither<TokenFailure, TokenAcquired>>();
                TokenAcquired cached = context.TokenInfo with { Source = TokenSource.Store, NewAccount = false };
                awaiter.Complete(new Right<TokenFailure, TokenAcquired>(cached));
                return awaiter;
            }
            return _authController.GetToken(context.Intent);
        }

        // PORTED_RVA: 0x537dfd0
        protected override SessionStepStatus OnResult(SessionContext context, IEither<TokenFailure, TokenAcquired> result)
        {
            if (result.IsLeft)
            {
                TokenFailure failure = result.AsLeft;
                CrashlyticsManager.LogCustom(string.Format("[auth] Token failed intent={0} reason={1} intent_rejected={2}", context.Intent.GetType().Name, failure.Reason, failure.IntentRejected));
                context.TokenFailure = failure;
                if (failure.IntentRejected)
                    context.Intent = new SessionIntent.Auto();
                context.Closure = new SessionClosure(failure.Reason, false);
                return SessionStepStatus.FailedTerminal;
            }

            TokenAcquired acquired = result.AsRight;
            CrashlyticsManager.LogCustom(string.Format("[auth] Token acquired source={0} new_account={1} stored={2}", acquired.Source, acquired.NewAccount, acquired.Stored));
            CrashlyticsManager.SetKey("auth_token_source", acquired.Source.ToString());
            context.Token = acquired.Token;
            context.TokenInfo = acquired;
            context.TokenFailure = null;
            context.Intent = new SessionIntent.Auto();
            return SessionStepStatus.Succeeded;
        }

        // PORTED_RVA: 0x537e410
        protected override SessionStepStatus OnException(SessionContext context, Exception exception)
        {
            CrashlyticsManager.LogCustom("[auth] Token exception " + exception.GetType().Name);
            context.Closure = new SessionClosure("sign_in_exception", false);
            return SessionStepStatus.FailedTerminal;
        }
    }
}
