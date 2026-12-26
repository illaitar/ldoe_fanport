namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class ConnectionInitializerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private enum InitializerType
        {
            Local = 0,
            Mobile = 1,
        }

        private global::Assets.Core.Manager.ConnectionInitializers.IConnectionInitializer _initializer;

        public override string StepId => "connection_initializer";
        public override string StepDescription => "Задаем параметры подключения";

        public ConnectionInitializerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _initializer = BuildConnectionInitializer();
            _initializer.OnInitialized += OnConnectionInitialized;
            _initializer.Activate();
        }

        private global::Assets.Core.Manager.ConnectionInitializers.IConnectionInitializer BuildConnectionInitializer()
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.ConnectionInitializerStep.InitializerType initializerType = GetInitializerType();
            switch (initializerType)
            {
                case global::Assets.Core.Manager.GameLoader.GameLoadSteps.ConnectionInitializerStep.InitializerType.Local:
                    return new global::Assets.Core.Manager.ConnectionInitializers.LocalConnectionInitializer(
                        _manager,
                        _context.ConnectionParams,
                        GetUrlBeautifier(_manager));
                case global::Assets.Core.Manager.GameLoader.GameLoadSteps.ConnectionInitializerStep.InitializerType.Mobile:
                    return new global::Assets.Core.Manager.ConnectionInitializers.MobileConnectionInitializer(
                        _manager,
                        _context.ConnectionParams,
                        GetUrlBeautifier(_manager));
                default:
                    throw new global::System.ArgumentOutOfRangeException();
            }
        }

        private global::Assets.Core.Manager.GameLoader.GameLoadSteps.ConnectionInitializerStep.InitializerType GetInitializerType()
        {
            return global::Assets.Core.Manager.GameLoader.GameLoadSteps.ConnectionInitializerStep.InitializerType.Mobile;
        }

        private global::Assets.Core.Manager.ConnectionInitializers.IConfigUrlParametrizer GetUrlBeautifier(global::Assets.Core.Manager.GameManager manager)
        {
            return new global::Assets.Core.Manager.ConnectionInitializers.ProdConnectionConfigUrlParametrizer(manager);
        }

        private void OnConnectionInitialized(global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo connectionInfo, int loadAttempts)
        {
            _initializer.OnInitialized -= OnConnectionInitialized;
            _context.ConnectionInfo = connectionInfo;
            _manager.ConnectionStatistics.SetConnectionInfo(connectionInfo);
            _manager.NetworkLogsManager = new global::Assets.Core.Manager.NetworkLogsManager(connectionInfo, _manager.AnalyticsManager);
            _manager.LoadingScreensManager.DefaultScreen.UpdateAlphaVersion(connectionInfo.IsAlphaVersion);
            _manager.LoadingScreensManager.DefaultScreen.SetLoadingInfoActive(connectionInfo.ShowLoadingInfo);
            _context.SyncChecker.SetConfigSyncVersion(connectionInfo.VersionSync);
            _context.SyncChecker.IsNeedCheckReferenceVersion(connectionInfo.CheckReferenceVersion);
            _context.SyncChecker.SetUseParserIgnoreRules(connectionInfo.UseParserIgnoreRules);
            if (_initializer.WasSystemRequirementDialogOpened)
            {
                StepAdditionalData = "show_system_requirement_dialog";
            }

            CallCompleted();
        }
    }
}
