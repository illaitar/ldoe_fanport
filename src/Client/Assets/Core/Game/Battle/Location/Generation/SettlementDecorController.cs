// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SettlementDecorController
using Assets.Core.Game.Battle.Location.Bunker.Traps;
using Assets.Core.Models.Traps;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SettlementDecorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.SettlementDecorContainer _container;

        // PORTED_RVA: 0x4adbbac
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _container = (SettlementDecorContainer)Container;
            _container.GeneratorSettlement.Init(manager, battleController, location, view);
            TrapDescription trapDescription = manager.References.Traps["settlement_trap"];
            foreach (TrapController trapController in _container.TrapControllers)
            {
                trapController.Init(manager, battleController, LocationModel, trapDescription, "settlement_trap");
            }
        }

        // PORTED_RVA: 0x4adbe4c
        public override void Dispose()
        {
            base.Dispose();
            _container.GeneratorSettlement.Dispose();
            foreach (TrapController trapController in _container.TrapControllers)
            {
                trapController.Dispose();
            }
        }

        // PORTED_RVA: 0x4adbfac
        public SettlementDecorController()
        {
        }
    }
}
