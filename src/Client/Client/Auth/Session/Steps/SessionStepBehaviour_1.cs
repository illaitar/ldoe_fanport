// PORTED_CLASS: Client.Auth.Session.Steps.SessionStepBehaviour`1
using System;
using Framework.Async.Awaiter;
using Framework.Legacy.Core.Now;
using Models.BehaviourStateMachine.States;

namespace Client.Auth.Session.Steps
{
    public abstract class SessionStepBehaviour<TResult> : IStateBehaviour<SessionContext>
    {
        private IAwaiter<TResult> _request;

        // PORTED_RVA: 0x7a86cb0
        // PORTED_RVA: 0x7a86cb8
        public SessionStepStatus Status { get; private set; }

        // PORTED_RVA: 0x7a86cc0
        public void Start(SessionContext context, INow now)
        {
            Status = SessionStepStatus.InProgress;
            _request = StartRequest(context);
        }

        // PORTED_RVA: 0x7a86cf0
        public void Update(SessionContext context, INow now)
        {
            if (Status == SessionStepStatus.InProgress && _request != null && _request.IsCompleted)
            {
                try
                {
                    Status = OnResult(context, _request.GetResult());
                }
                catch (Exception ex)
                {
                    Status = OnException(context, ex);
                }
            }
        }

        // PORTED_RVA: 0x7a86edc
        public SessionContext Complete(SessionContext context, INow now)
        {
            _request = null;
            Status = SessionStepStatus.None;
            return context;
        }

        // PORTED_RVA: 0x7a86f10
        public bool IsCompleted(SessionContext context, INow now)
        {
            return Status > SessionStepStatus.InProgress;
        }

        protected abstract IAwaiter<TResult> StartRequest(SessionContext context);
        protected abstract SessionStepStatus OnResult(SessionContext context, TResult result);
        protected abstract SessionStepStatus OnException(SessionContext context, Exception exception);

        // PORTED_RVA: 0x7a86f20
        protected SessionStepBehaviour()
        {
        }
    }
}
