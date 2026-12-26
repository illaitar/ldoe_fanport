namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class InitConnectionLostDialogStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "init_connection_lost_dialog";
        public override string StepDescription => "Инициализируем окно с сообщением о потере соединения";

        public InitConnectionLostDialogStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.ModalDialogsManager.ConnectionLostDialog.InitBtlConnect();
            _manager.ModalDialogsManager.SignInDialog.InitBtlConnect();
            CallCompleted();
        }
    }
}
