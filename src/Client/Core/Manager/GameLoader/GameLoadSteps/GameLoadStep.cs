namespace Core.Manager.GameLoader.GameLoadSteps
{
    public abstract class GameLoadStep : global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;
        protected readonly global::Assets.Core.Manager.IGameManagerContext _context;

        public abstract string StepId { get; }
        public abstract string StepDescription { get; }
        public bool Completed { get; private set; }
        public bool Failed { get; private set; }
        public string StepAdditionalData { get; protected set; }

        protected GameLoadStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context)
        {
            _manager = manager;
            _context = context;
            StepAdditionalData = string.Empty;
        }

        public void Load()
        {
            OnLoad();
        }

        protected abstract void OnLoad();

        public virtual void Unpause()
        {
        }

        protected void CallCompleted()
        {
            Completed = true;
        }

        protected void CallFailed()
        {
            Completed = true;
            Failed = true;
        }
    }
}
