namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class GameLoadEndAnalyticsStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "game_load_end";
        public override string StepDescription => "Отправляем трек об окончании загрузки игры game_load_end";

        public GameLoadEndAnalyticsStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            CallCompleted();
        }
    }
}
