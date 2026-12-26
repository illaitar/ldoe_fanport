using global::Assets.Core.Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class HostConnectionStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Manager.NetworkContext _networkContext;

        public override string StepId => "host_connection";
        public override string StepDescription => "Устанавливаем соединение с сервером";

        public HostConnectionStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, global::Assets.Core.Manager.NetworkContext networkContext)
            : base(manager, context)
        {
            _networkContext = networkContext;
        }

        protected override void OnLoad()
        {
            _manager.StartCoroutine(StartConnect());
        }

        private global::System.Collections.IEnumerator StartConnect()
        {
            string lastError = string.Empty;
            for (int i = 0; i < _context.ConnectionInfo.SocketUrls.Count; i++)
            {
                yield return new global::UnityEngine.WaitForSeconds(_context.HostConnectionDelay);
                global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Framework.Legacy.Core.Either.IEither<string, global::Models.Unit.Unit>> awaiter =
                    _manager.RequestManager.CreateHost(
                        _context.ConnectionInfo.SocketUrls[i],
                        _context.ConnectionInfo,
                        _context.ConnectionParams,
                        _networkContext);
                yield return awaiter.WaitByRoutine();
                global::Framework.Legacy.Core.Either.IEither<string, global::Models.Unit.Unit> result = awaiter.GetResult();
                if (result.IsRight)
                {
                    CallCompleted();
                    yield break;
                }

                lastError = result.AsLeft;
            }

            global::Assets.Core.Manager.CrashlyticsManager.LogException(
                new global::Assets.Core.Exceptions.FirstCustomException(
                    "Host connection failed after all attempts",
                    new global::System.Diagnostics.StackTrace().ToString()));
            _manager.ModalDialogsManager.ShowNotifyAndQuitDialogWithError(lastError);
        }
    }
}
