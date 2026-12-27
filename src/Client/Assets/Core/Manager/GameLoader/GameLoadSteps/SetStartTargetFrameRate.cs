namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class SetStartTargetFrameRate : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "set_start_target_framerate";
        public override string StepDescription => "Устанавливаем целевую частоту кадров (FPS)";

        public SetStartTargetFrameRate(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::UnityEngine.Application.targetFrameRate = GetStartTargetFps();
            global::Client.Utils.GraphicsStartupDiagnostics.TrackOnce(_manager.AnalyticsManager);
            CallCompleted();
        }

        private int GetStartTargetFps()
        {
            if (_manager.ConnectionInfo.Force30Fps || !_manager.ConnectionInfo.SaveTargetFpsBetweenSessions)
            {
                return 30;
            }

            int defaultFps = global::Assets.Core.Manager.SystemRequirementHelper.GetDeviceDefaultFps(_manager.Player, _manager.References);
            int savedFps = global::Utils.LdoePlayerPrefs.GetInt("fps", defaultFps);
            if (savedFps >= 120)
            {
                return 120;
            }
            return savedFps == 60 ? 60 : 30;
        }
    }
}
