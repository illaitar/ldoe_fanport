// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ShowLocationObjectInventoryFilledObjectComponentController
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ShowLocationObjectInventoryFilledObjectComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.ShowLocationObjectInventoryFilledComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer _bucketContainer;
        private global::Assets.Core.Models.InventoryModels.IInventories _inventories;

        // PORTED_RVA: 0x4b1cf64
        public ShowLocationObjectInventoryFilledObjectComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.ShowLocationObjectInventoryFilledComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _bucketContainer = (global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer)_locationObjectContainer;
        }

        // PORTED_RVA: 0x4b1d048
        protected override void OnInit()
        {
            _inventories = _locationObject.GetInventory(_context.LocationModel, ComponentDescription.InventoryKind);
            _bucketContainer.SetVisible(NeedToShow());
            if (_inventories != null)
            {
                _inventories.InventoryChanged += OnChanged;
            }
        }

        // PORTED_RVA: 0x4b1d2bc
        private void OnChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            _bucketContainer.SetVisible(NeedToShow());
        }

        // PORTED_RVA: 0x4b1d208
        private bool NeedToShow()
        {
            return _inventories != null && !_inventories.IsEmpty();
        }

        // PORTED_RVA: 0x4b1d36c
        protected override void OnDispose()
        {
            if (_inventories != null)
            {
                _inventories.InventoryChanged -= OnChanged;
            }
        }
    }
}
