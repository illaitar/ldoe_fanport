namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ReloadPlayerFromJSONStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "reload_player_from_json";
        public override string StepDescription => "Подгружаем игрока из json";

        public ReloadPlayerFromJSONStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _context.PlayerMigratedData = _manager.References.PlayerNode;
            CallCompleted();
        }
    }
}
