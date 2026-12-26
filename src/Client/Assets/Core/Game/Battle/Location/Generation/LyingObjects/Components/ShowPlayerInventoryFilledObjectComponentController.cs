// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ShowPlayerInventoryFilledObjectComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ShowPlayerInventoryFilledObjectComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer _fishingPondBucketContainer;

        // PORTED_RVA: 0x4b1d46c
        public ShowPlayerInventoryFilledObjectComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _fishingPondBucketContainer = (global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer)_locationObjectContainer;
        }

        // PORTED_RVA: 0x4b1d550
        protected override void OnInit()
        {
            _fishingPondBucketContainer.SetVisible(NeedToShow());
            _context.Player.PlayerInventories.Get(ComponentDescription.Inventory).InventoryChanged += OnChanged;
        }

        // PORTED_RVA: 0x4b1d7cc
        private void OnChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            _fishingPondBucketContainer.SetVisible(NeedToShow());
        }

        // PORTED_RVA: 0x4b1d6f0
        private bool NeedToShow()
        {
            return !_context.Player.PlayerInventories.Get(ComponentDescription.Inventory).IsEmpty();
        }

        // PORTED_RVA: 0x4b1d87c
        protected override void OnDispose()
        {
            _context.Player.PlayerInventories.Get(ComponentDescription.Inventory).InventoryChanged -= OnChanged;
        }
    }
}
