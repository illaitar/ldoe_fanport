namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public sealed class HelpshiftInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "helpshift_init";
        public override string StepDescription => "Инициализируем HelpShift";

        public HelpshiftInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Client.Game.Dialogs.HelpshiftProvider.HelpshiftProvider.Init();
            CallCompleted();
        }
    }
}
