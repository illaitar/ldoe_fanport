namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class FirebaseCheckDependenciesStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "FirebaseCheckDependenciesStep";
        public override string StepDescription => "Проверка зависимостей Firebase";

        public FirebaseCheckDependenciesStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            bool realFirebase = global::Assets.ThirdParty.NativeUtils.AndroidNativeUtils.IsGooglePlayServicesAvailable
                && global::Assets.Core.Manager.CrashlyticsManager.IsFirebaseInitialized;
            global::Client.Manager.Analytics.FirebaseAnalytics.FirebaseAnalyticsManager.Init(
                realFirebase,
                new global::System.Collections.Generic.List<global::Client.Manager.Analytics.FirebaseAnalytics.IFirebaseAnalyticEvent>());
            CallCompleted();
        }
    }
}
