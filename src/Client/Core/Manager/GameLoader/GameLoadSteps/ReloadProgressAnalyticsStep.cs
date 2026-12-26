namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ReloadProgressAnalyticsStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "reload_progress_analytics_step";
        public override string StepDescription => "Перезагружаем прогресс в AnalyticsManager";

        public ReloadProgressAnalyticsStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.AnalyticsManager.MarkReloadProgress();
            CallCompleted();
        }
    }
}
