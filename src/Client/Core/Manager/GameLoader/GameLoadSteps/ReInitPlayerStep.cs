using global::Assets.Core.Extensions;
using global::Extensions;

namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class ReInitPlayerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "reinit_player";
        public override string StepDescription => "Перезагружаем игрока и локации";

        public ReInitPlayerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            _manager.PlayersManager.Dispose();
            await _manager.PlayersManager.Init(_manager, _context.PlayerMigratedData.TryGetNode("player"));
            _manager.LocationsManager.Init(_manager, _context.PlayerMigratedData.TryGetNode("locations"));
            _manager.PlayersManager.Self.InitParts(_manager.Engine);
            ClearRawData();
            CallCompleted();
        }

        private void ClearRawData()
        {
            _context.PlayerMigratedData = null;
            _context.PlayerLoadedData = null;
        }
    }
}
