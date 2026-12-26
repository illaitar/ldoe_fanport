namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class FreezeSingleRequests : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "freeze_single_requests";
        public override string StepDescription => "Блокируем отправку запросов на сервер";

        public FreezeSingleRequests(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Manager.Requests.Socket.SocketRequest.Freeze();
            CallCompleted();
        }
    }
}
