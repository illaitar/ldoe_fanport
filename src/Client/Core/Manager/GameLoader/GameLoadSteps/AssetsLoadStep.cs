namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class AssetsLoadStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "assets_load";
        public override string StepDescription => "Подгружаем ассеты";

        public AssetsLoadStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            global::Client.Manager.Analytics.FirebaseAnalytics.FirebaseAnalyticsManager.LogEvent("start_game");
            LoadReferencesStep.StartBackgroundPreload();
            global::UnityEngine.TextAsset textAsset = await new global::Assets.Core.Any.Addressable.BundleLoader(string.Empty).GetAsync<global::UnityEngine.TextAsset>("base_data");
            if (textAsset == null)
            {
                global::System.Diagnostics.StackTrace stackTrace = new global::System.Diagnostics.StackTrace();
                global::Assets.Core.Manager.CrashlyticsManager.LogException(
                    new global::Assets.Core.Exceptions.FirstCustomException("Base data wasn't loaded", stackTrace.ToString()));
                return;
            }

            string jsonText = textAsset.text;
            _context.BaseRawData = await global::System.Threading.Tasks.Task.Run(
                () => (global::System.Collections.Generic.IDictionary<string, object>)global::fastJSON.JSON.Parse(jsonText));
            CallCompleted();
        }
    }
}
