namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class UnfreezeSingleRequests : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "unfreeze_single_requests";
        public override string StepDescription => "Активируем отправку запросов на сервер";

        public UnfreezeSingleRequests(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Manager.Requests.Socket.SocketRequest.Unfreeze();
            CallCompleted();
        }
    }
}
