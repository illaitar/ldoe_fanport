namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class SyncControllersLoadStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private global::Assets.Core.Sync.Controllers.SyncLoadStepController _stepController;

        public override string StepId => "sync_controllers_load";
        public override string StepDescription => "Инициализируем синхронные механики";

        public SyncControllersLoadStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _stepController = new global::Assets.Core.Sync.Controllers.SyncLoadStepController(_manager, _context);
            _stepController.Activate();
            CallCompleted();
        }
    }
}
