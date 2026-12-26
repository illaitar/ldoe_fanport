// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectInventoryComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class LocationObjectInventoryComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.LocationObjectInventoryComponentDescription>
    {
        // PORTED_RVA: 0x4b0f654
        public LocationObjectInventoryComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.LocationObjectInventoryComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b0f6cc
        protected override void OnInit()
        {
            if (ComponentDescription.IsFilled(_context.LocationModel, _locationObject))
            {
                global::Assets.Core.Models.InventoryModels.IInventories defaultInventory = ComponentDescription.GetDefault(_locationObject);
                global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
                arguments.Set("inventories", defaultInventory);
                _context.References.Rewards[ComponentDescription.FillReward].Reward.Award(_context.Player, arguments);
                ComponentDescription.MarkFilled(_context.LocationModel, _locationObject);
            }
        }

        // PORTED_RVA: 0x4b0f938
        protected override void OnDispose()
        {
        }
    }
}
