namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class GameLoadStartAnalyticsStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "game_load_start";
        public override string StepDescription => "Отправляем трек о начале загрузки игры game_load_start";

        public GameLoadStartAnalyticsStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.IGameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            CallCompleted();
        }
    }
}
