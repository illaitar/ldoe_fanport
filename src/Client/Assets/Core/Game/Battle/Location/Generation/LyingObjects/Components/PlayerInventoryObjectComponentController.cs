// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PlayerInventoryObjectComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PlayerInventoryObjectComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Builder.IPlayerInventoryObjectComponentContainer _container;

        // PORTED_RVA: 0x4b16ca0
        public PlayerInventoryObjectComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Builder.IPlayerInventoryObjectComponentContainer)_locationObjectContainer;
        }

        // PORTED_RVA: 0x4b16d84
        protected override void OnInit()
        {
            global::Assets.Core.Models.InventoryModels.IInventories inventories = _context.Player.PlayerInventories.Get(ComponentDescription.Inventory);
            inventories.InventoryChanged += OnChanged;
            _container.InitPlayerInventory(inventories);
        }

        // PORTED_RVA: 0x4b16f18
        private void OnChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            _container.UpdatePlayerInventory(inventories);
        }

        // PORTED_RVA: 0x4b16fc4
        protected override void OnDispose()
        {
            global::Assets.Core.Models.InventoryModels.IInventories inventories = _context.Player.PlayerInventories.Get(ComponentDescription.Inventory);
            inventories.InventoryChanged -= OnChanged;
        }
    }
}
