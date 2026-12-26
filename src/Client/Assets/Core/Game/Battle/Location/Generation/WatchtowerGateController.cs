// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.WatchtowerGateController
using Assets.Core.Game.Battle.Location.Triggers;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class WatchtowerGateController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        public global::Assets.Core.Game.Battle.Location.Bunker.BunkerSceneObjectController BunkerSceneObjectController;
        private global::Assets.Core.Models.Users.LocationObject.ILocationObject _simpleLocationObject;

        // PORTED_RVA: 0x4ae1b88
        // PORTED_RVA: 0x4ae1b90
        public global::Assets.Core.Game.Battle.Location.Triggers.HackDoorTriggerController GateController { get; private set; }

        // PORTED_RVA: 0x4ae1b98
        public override global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _simpleLocationObject;

        // PORTED_RVA: 0x4ae1ba0
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            GateController = BunkerSceneObjectController.Controller as HackDoorTriggerController;
            View = view;
            CreateLocationObject(battleController);
            GateController.Init(manager, battleController, location, BunkerSceneObjectController.Id, BunkerSceneObjectController.RequirementId, BunkerSceneObjectController.PlayerRequirementId, BunkerSceneObjectController.CoordsKey);
            foreach (PhysicalCollisionController physicalCollisionController in Container.PhysicalCollisionControllers)
            {
                physicalCollisionController.Init(_locationObject);
                physicalCollisionController.OnExit += _locationObject.CallExit;
                physicalCollisionController.OnEnter += _locationObject.CallEnter;
            }
            _simpleLocationObject = GateController.LocationObject;
        }

        // PORTED_RVA: 0x4ae1f4c
        protected override string GetLocationObjectId()
        {
            return GateController.ControllerTag;
        }

        // PORTED_RVA: 0x4ae1f6c
        public override void Dispose()
        {
            base.Dispose();
            if (GateController != null)
            {
                GateController.Dispose();
            }
        }

        // PORTED_RVA: 0x4ae2000
        public WatchtowerGateController()
        {
        }
    }
}
