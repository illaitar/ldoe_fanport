namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class CompletedStep : global::Core.Manager.GameLoader.GameLoadSteps.IGameLoadStep
    {
        public static global::Core.Manager.GameLoader.GameLoadSteps.CompletedStep Instance { get; } = new global::Core.Manager.GameLoader.GameLoadSteps.CompletedStep();

        public string StepId => string.Empty;
        public string StepDescription => string.Empty;
        public bool Completed => true;
        public bool Failed => false;
        public string StepAdditionalData => string.Empty;

        private CompletedStep()
        {
        }

        public void Load()
        {
        }

        public void Unpause()
        {
        }
    }
}
