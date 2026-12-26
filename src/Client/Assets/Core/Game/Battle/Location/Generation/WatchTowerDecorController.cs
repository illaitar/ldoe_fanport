// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.WatchTowerDecorController
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class WatchTowerDecorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        public global::Assets.Core.Game.Battle.Location.Generation.TerminalWatchTowerDecorController TerminalWatchTowerDecorController;

        // PORTED_RVA: 0x4ae1af8
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            TerminalWatchTowerDecorController.Init(manager, battleController, location, view);
        }

        // PORTED_RVA: 0x4ae1b54
        public override void Dispose()
        {
            base.Dispose();
            TerminalWatchTowerDecorController.Dispose();
        }

        // PORTED_RVA: 0x4ae1b80
        public WatchTowerDecorController()
        {
        }
    }
}
