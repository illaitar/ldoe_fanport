namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class InterruptOutdatedClientGameLoadStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "interrupt_outdated_client_game_load_step";
        public override string StepDescription => "Проверяем, что игрок не заходил с более новой версии клиента";

        public InterruptOutdatedClientGameLoadStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (global::Assets.Core.Manager.OutdatedClientChecker.IsOutdated(_manager))
            {
                _manager.ModalDialogsManager.UpdateGameDialogController.Show();
                CallFailed();
                return;
            }

            CallCompleted();
        }
    }
}
