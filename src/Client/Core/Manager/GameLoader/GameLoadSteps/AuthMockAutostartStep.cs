namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class AuthMockAutostartStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private const float StartTimeoutSeconds = 15f;

        public override string StepId => "auth_mock_autostart";
        public override string StepDescription => "Автозапуск внешнего AuthMockServer (дев-опция)";

        public static bool ExternalMockRequested =>
            global::Utils.Options.UseExternalAuthMock
            && !global::Assets.Core.Helpers.UiTestSettingsContainer.SuppressEditorTooling
            && !global::Utils.Options.IsOfflineServer;

        public AuthMockAutostartStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            if (global::Utils.Options.UseExternalAuthMock)
            {
                _ = global::Utils.Options.IsOfflineServer;
            }

            if (ExternalMockRequested && global::UnityEngine.Application.isEditor)
            {
                try
                {
                    await EnsureMockRunning();
                }
                finally
                {
                    CallCompleted();
                }

                return;
            }

            CallCompleted();
        }

        private static global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> EnsureMockRunning()
        {
            global::Framework.Legacy.Core.Awaiter.Awaiter<bool> awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<bool>();
            awaiter.Complete(false);
            return awaiter;
        }
    }
}
