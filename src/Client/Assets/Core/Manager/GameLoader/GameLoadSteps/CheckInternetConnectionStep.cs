namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class CheckInternetConnectionStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "check_internet_connection";
        public override string StepDescription => "Проверяем подключение к интернету";

        public CheckInternetConnectionStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            // DISABLED_SCOPE: offline mode skips live internet probe
            CallCompleted();
        }
    }
}
