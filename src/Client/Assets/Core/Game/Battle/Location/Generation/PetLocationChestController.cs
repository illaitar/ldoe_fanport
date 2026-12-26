// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.PetLocationChestController
namespace Assets.Core.Game.Battle.Location.Generation
{
    public class PetLocationChestController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        // PORTED_RVA: 0x4ad6d18
        public override string ControllerTag => "pet_loot";

        // PORTED_RVA: 0x4ad6d58
        public global::Assets.Core.Game.Battle.Location.Generation.PetLocationChestContainer PetContainer => (global::Assets.Core.Game.Battle.Location.Generation.PetLocationChestContainer)Container;

        // PORTED_RVA: 0x4ad6dd0
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            base.Init(container, locationObject, context, viewContext);
            LootModel.SetWaypoints(PetContainer.Waypoints);
        }

        // PORTED_RVA: 0x4ad6e10
        public PetLocationChestController()
        {
        }
    }
}
