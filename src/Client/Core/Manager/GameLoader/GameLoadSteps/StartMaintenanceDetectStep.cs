namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class StartMaintenanceDetectStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "start_maintenance_detect";
        public override string StepDescription => "Проверяем, нужно ли показать окно о технических работах";

        public StartMaintenanceDetectStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _context.MaintainanceDetector.StartDetect();
            CallCompleted();
        }
    }
}
