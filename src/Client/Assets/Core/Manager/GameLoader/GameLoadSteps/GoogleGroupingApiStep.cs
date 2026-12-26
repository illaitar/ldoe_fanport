namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class GoogleGroupingApiStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly bool _clearCache;

        public override string StepId => "GoogleGroupingApiStep";
        public override string StepDescription => "GoogleGroupingApiStep";

        public GoogleGroupingApiStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context, bool clearCache)
            : base(manager, context)
        {
            _clearCache = clearCache;
        }

        protected override void OnLoad()
        {
            _manager.LdoeGoogleGroupingApi.Start(_clearCache);
            CallCompleted();
        }
    }
}
