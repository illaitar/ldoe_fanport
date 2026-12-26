namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class HuaweiSilentMigrationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Client.Manager.BigQuery.IBigQueryLogger _bigQueryLogger;

        public override string StepId => "huawei_silent_migration";
        public override string StepDescription => "Миграция Huawei";

        public HuaweiSilentMigrationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context)
            : base(manager, context)
        {
            _bigQueryLogger = new global::Client.Manager.BigQuery.BigQueryLogger(manager.AnalyticsManager);
        }

        protected override void OnLoad()
        {
            CallCompleted();
            if (global::Assets.Core.Any.Platform.CurrentEnvironment == global::Assets.Core.Any.Platform.Environment.Editor
                || global::Assets.Core.Any.Platform.CurrentAndroid != global::Assets.Core.Any.Platform.Android.Huawei)
            {
                return;
            }

            if (!_manager.ConnectionInfo.HuaweiMigrationSettings.HuaweiSilentMigration)
            {
                LogBreadcrumb("[HUAWEI_MIGRATION] Silent migration disabled, skip migration");
                return;
            }

            if (_manager.GameSessionManager.CurrentSession.IsActive)
            {
                LogBreadcrumb("[HUAWEI_MIGRATION] Session already active, start migration now");
                RunMigration();
                return;
            }

            LogBreadcrumb("[HUAWEI_MIGRATION] Session not active, wait for session open");
            _manager.GameSessionManager.SessionOpened += OnSessionOpened;
        }

        private void OnSessionOpened(global::Client.Auth.Session.IGameSession gameSession)
        {
            LogBreadcrumb("[HUAWEI_MIGRATION] Session has opened, start migration now");
            _manager.GameSessionManager.SessionOpened -= OnSessionOpened;
            RunMigration();
        }

        private static void LogBreadcrumb(string message)
        {
            global::Assets.Core.Manager.CrashlyticsManager.LogCustom(message);
        }

        private void RunMigration()
        {
        }
    }
}
