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
            // DISABLED_SCOPE: offline mode constructs local ConnectionInfo without fetching remote ldoez_config.json.gz
            global::System.Collections.Generic.Dictionary<string, object> offlineNode =
                new global::System.Collections.Generic.Dictionary<string, object>
                {
                    { "version_sync", "22" },
                    { "check_reference_version", false },
                    { "reference_checksum", "ba639bf1d655ab47edd76b26087c113e" },
                    { "sync_reference_checksum", "f879ece59a14fb148ba68fd84ff6b6d8" },
                    { "show_patch_note", false },
                    { "save_target_fps_between_sessions", true },
                    { "force_30fps", false },
                    { "load_references_time_out", 30f },
                    { "enable_token_storage_auth", false },
                    { "enable_cloud_save_auth", false },
                    { "fluent_analytics_enable", false },
                    { "send_connection_statistics", false }
                };
            global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo offlineInfo =
                new global::Assets.Core.Manager.ConnectionInitializers.ConnectionInfo(offlineNode, 30, _manager.Platform);
            OnConnectionInitialized(offlineInfo, 1);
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
            if (_initializer != null)
            {
                _initializer.OnInitialized -= OnConnectionInitialized;
            }
            _context.ConnectionInfo = connectionInfo;
            _manager.ConnectionStatistics.SetConnectionInfo(connectionInfo);
            _manager.NetworkLogsManager = new global::Assets.Core.Manager.NetworkLogsManager(connectionInfo, _manager.AnalyticsManager);
            _manager.LoadingScreensManager.DefaultScreen.UpdateAlphaVersion(connectionInfo.IsAlphaVersion);
            _manager.LoadingScreensManager.DefaultScreen.SetLoadingInfoActive(connectionInfo.ShowLoadingInfo);
            _context.SyncChecker.SetConfigSyncVersion(connectionInfo.VersionSync);
            _context.SyncChecker.IsNeedCheckReferenceVersion(connectionInfo.CheckReferenceVersion);
            _context.SyncChecker.SetUseParserIgnoreRules(connectionInfo.UseParserIgnoreRules);
            if (_initializer != null && _initializer.WasSystemRequirementDialogOpened)
            {
                StepAdditionalData = "show_system_requirement_dialog";
            }

            CallCompleted();
        }
    }
}
