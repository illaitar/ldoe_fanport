namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class SyncSynchronizationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "synchronization_step";
        public override string StepDescription => "Синхронизируем версию клиента с сервером";

        public SyncSynchronizationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Models.Entity.EntityContext entityContext = _manager.EntityContext;
            long version = entityContext.SyncModels.UserModel.Resources["resources_version"].Amount;
            global::Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizer synchronizer =
                new global::Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizer(
                    new global::Assets.Core.Models.InventoryModels.SyncSynchronization.SyncSynchronizerContext(entityContext));

            if (synchronizer.Synchronize())
            {
                entityContext.Player.ServerCommandModel.SetVersion(version);
            }

            CallCompleted();
        }
    }
}
