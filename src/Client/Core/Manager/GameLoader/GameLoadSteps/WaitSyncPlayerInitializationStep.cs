namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class WaitSyncPlayerInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "wait_sync_player";
        public override string StepDescription => "Инициализируем синхронную модель игрока";

        public WaitSyncPlayerInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (_manager.SyncGameManager.Models.UserModel.IsInited)
            {
                CallCompleted();
                return;
            }

            _manager.SyncGameManager.Models.UserModel.Inited += OnUserModelInitialized;
        }

        private void OnUserModelInitialized(bool isFirstWhole)
        {
            _manager.SyncGameManager.Models.UserModel.Inited -= OnUserModelInitialized;
            CallCompleted();
        }
    }
}
