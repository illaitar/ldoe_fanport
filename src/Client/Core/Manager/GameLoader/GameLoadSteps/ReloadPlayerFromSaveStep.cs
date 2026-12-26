namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ReloadPlayerFromSaveStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "reload_player_from_save";
        public override string StepDescription => "Подгружаем игрока из сохранения";

        public ReloadPlayerFromSaveStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            CallCompleted();
        }
    }
}
