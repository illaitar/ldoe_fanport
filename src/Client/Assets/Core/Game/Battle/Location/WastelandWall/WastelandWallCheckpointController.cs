// PORTED_CLASS: Assets.Core.Game.Battle.Location.WastelandWall.WastelandWallCheckpointController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.WastelandWall
{
    public class WastelandWallCheckpointController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.WastelandWall.WastelandWallCheckpointContainer _container;

        // PORTED_RVA: 0x4abeb88
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _container = (global::Assets.Core.Game.Battle.Location.WastelandWall.WastelandWallCheckpointContainer)Container;
            foreach (global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController subController in _container.SubControllers)
            {
                subController.Init(manager, battleController, location, view);
                BattleController.LocationController.ObjectsCollection.AddToChild(subController.LocationObject, subController);
            }
        }

        // PORTED_RVA: 0x4abee18
        public override void Dispose()
        {
            foreach (global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController subController in _container.SubControllers)
            {
                subController.Dispose();
                BattleController.LocationController.ObjectsCollection.RemoveFromChild(subController.LocationObject);
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4abefc8
        public WastelandWallCheckpointController()
        {
        }
    }
}
