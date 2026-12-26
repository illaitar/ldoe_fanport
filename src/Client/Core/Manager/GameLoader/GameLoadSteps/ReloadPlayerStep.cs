namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ReloadPlayerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::System.Collections.Generic.IDictionary<string, object> _playerData;

        public override string StepId => "reload_player";
        public override string StepDescription => "Перезагружаем игрока";

        public ReloadPlayerStep(
            global::Assets.Core.Manager.GameManager manager,
            global::Assets.Core.Manager.GameManagerContext context,
            global::System.Collections.Generic.IDictionary<string, object> playerData)
            : base(manager, context)
        {
            _playerData = playerData;
        }

        protected override async void OnLoad()
        {
            global::Assets.Core.Manager.PlayerLoadResult result = await new global::Assets.Core.Manager.PlayerLoader(_manager).ReloadProgress(_playerData);
            if (result != null)
            {
                _context.PlayerMigratedData = result.MigratedSave;
                _context.PlayerLoadedData = result.ServerResponse;
                CallCompleted();
            }
        }
    }
}
