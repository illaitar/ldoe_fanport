namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class CheckSyncReferenceVersionStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Manager.ModalDialogsManager _view;

        public override string StepId => "check_sync_reference_version_step";
        public override string StepDescription => "Проверяем версию синхронных справочников";

        public CheckSyncReferenceVersionStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, global::Assets.Core.Manager.ModalDialogsManager view)
            : base(manager, context)
        {
            _view = view;
        }

        protected override void OnLoad()
        {
            if (_manager.SyncChecker.IsSyncReferencesVersionAllow)
            {
                CallCompleted();
                return;
            }

            _manager.AnalyticsManager.SendTrack("step", StepId, "fail");
            _view.ShowNotifyAndQuitDialog("system_requirements_dialog_title", "sync_error_reload_description", "");
        }
    }
}
