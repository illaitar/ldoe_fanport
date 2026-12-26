// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.BunkerLocationDecorObjectController
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class BunkerLocationDecorObjectController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.BunkerLocationDecorContainer _container;
        private global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView _view;

        // PORTED_RVA: 0x4ac9c78
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _view = view;
            _container = (BunkerLocationDecorContainer)Container;
            _container.ComputerController.Init(manager, battleController, location);
            _container.LiftController.Init(manager, battleController);
            _locationObject = new SimpleLocationObject(_view.Id);
            _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Init(_locationObject);
                physicalCollisionController.OnExit += _locationObject.CallExit;
                physicalCollisionController.OnEnter += _locationObject.CallEnter;
            }
        }

        // PORTED_RVA: 0x4aca0d4
        public override void Dispose()
        {
            base.Dispose();
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Dispose();
                physicalCollisionController.OnExit -= _locationObject.CallExit;
                physicalCollisionController.OnEnter -= _locationObject.CallEnter;
            }
            _locationObjectController.Dispose();
            _container.ComputerController.Dispose();
            _container.LiftController.Dispose();
        }

        // PORTED_RVA: 0x4aca6b0
        public BunkerLocationDecorObjectController()
        {
        }
    }
}
