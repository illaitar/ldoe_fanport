namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class StartSyncReferencesVersionStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Sync.Controllers.SyncReferencesVersionController _controller;

        public override string StepId => "start_sync_references_version";
        public override string StepDescription => "Не используется";

        public StartSyncReferencesVersionStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, global::Assets.Core.Sync.Controllers.SyncReferencesVersionController controller)
            : base(manager, context)
        {
            _controller = controller;
        }

        protected override void OnLoad()
        {
            _controller.Activate();
            CallCompleted();
        }
    }
}
