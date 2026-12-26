namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class InterruptBannedGameLoadStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Manager.BanController _banController;

        public override string StepId => "interrupt_banned_game_load_step";
        public override string StepDescription => "Инициализируем и выдаем бан, если есть";

        public InterruptBannedGameLoadStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, global::Assets.Core.Manager.BanController banController)
            : base(manager, context)
        {
            _banController = banController;
        }

        protected override void OnLoad()
        {
            _manager.BanController.Activate();
            if (_banController.IsBanned)
            {
                CallFailed();
                return;
            }

            CallCompleted();
        }
    }
}
