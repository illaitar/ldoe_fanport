namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class DeepLinkingInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Manager.AppsFlyerTrackerCallbacks _tracker;

        public override string StepId => "deep_link_init";
        public override string StepDescription => "Инициализируем DeepLinks";

        public DeepLinkingInitializationStep(
            global::Assets.Core.Manager.GameManager manager,
            global::Assets.Core.Manager.GameManagerContext context,
            global::Assets.Core.Manager.AppsFlyerTrackerCallbacks tracker)
            : base(manager, context)
        {
            _tracker = tracker;
        }

        protected override void OnLoad()
        {
            _manager.DeepLinkingManager.Init(_manager);
            CallCompleted();
        }
    }
}
