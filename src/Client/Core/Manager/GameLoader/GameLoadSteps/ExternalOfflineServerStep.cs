namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ExternalOfflineServerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "external_offline_server";
        public override string StepDescription => "Сборка и запуск внешнего оффлайн-сервера из ветки (дев-опция редактора)";

        public ExternalOfflineServerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            CallCompleted();
        }
    }
}
