namespace Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator
{
    public abstract class ResourceMigrationCalculator : global::Assets.Core.Manager.GameLoader.GameLoadSteps.ResourceMigrationCalculator.IResourceMigrationCalculator
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;

        protected ResourceMigrationCalculator(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
        }

        public abstract void Calculate(global::Core.Manager.GameLoader.GameLoadSteps.MigrationPayload payload);
    }
}
