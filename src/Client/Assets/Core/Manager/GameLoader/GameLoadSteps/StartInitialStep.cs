namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class StartInitialStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "start_initial";
        public override string StepDescription => "Инициализиуем необходимую для загрузки логику : LoadManager, ModalDialogsManager";

        public StartInitialStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            global::Assets.Core.Factory.FactoryManager.Init();
            await _manager.LoadManager.Init();
            await _manager.LoadingScreensManager.Init(_manager);
            await _manager.ModalDialogsManager.Init(_manager);
            CallCompleted();
        }
    }
}
