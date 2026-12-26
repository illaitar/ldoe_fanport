namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class AppsFlyerInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "AppsFlyerInitializationStep";
        public override string StepDescription => "Инициализируем аналитику AppsFlyer";

        public AppsFlyerInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            await _manager.AnalyticsManager.InitAppsFlyer();
            _manager.PlayersManager.OfferVersions();
            CallCompleted();
        }
    }
}
