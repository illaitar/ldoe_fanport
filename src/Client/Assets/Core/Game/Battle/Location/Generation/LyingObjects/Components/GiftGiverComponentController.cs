// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.GiftGiverComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class GiftGiverComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription>
    {
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IGiftGiverLocationObjectContainer _container;
        private bool _isEmptyInventory;
        private readonly global::Assets.Core.Models.InventoryModels.IInventories _playerInventories;

        // PORTED_RVA: 0x4b0ce90
        public GiftGiverComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.PlayerInventoryObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IGiftGiverLocationObjectContainer)_locationObjectContainer;
            _playerInventories = _context.Player.Get<global::Assets.Core.Models.PlayerInventories.PlayerInventoriesModel>("player_inventories").Get(componentDescription.Inventory);
        }

        // PORTED_RVA: 0x4b0cff4
        protected override void OnInit()
        {
            _isEmptyInventory = _playerInventories.IsEmpty();
            UpdateView(_isEmptyInventory);
            _playerInventories.InventoryChanged += PlayerInventoryChanged;
        }

        // PORTED_RVA: 0x4b0d270
        private void PlayerInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            bool isEmpty = _playerInventories.IsEmpty();
            if (_isEmptyInventory != isEmpty)
            {
                _isEmptyInventory = isEmpty;
                UpdateView(_isEmptyInventory, true);
            }
        }

        // PORTED_RVA: 0x4b0d160
        private void UpdateView(bool isEmptyInventory, bool isAnimated = false)
        {
            if (isEmptyInventory)
            {
                _container.Hide(isAnimated);
            }
            else
            {
                _container.Show(isAnimated);
            }
        }

        // PORTED_RVA: 0x4b0d340
        protected override void OnDispose()
        {
            _playerInventories.InventoryChanged -= PlayerInventoryChanged;
        }
    }
}
