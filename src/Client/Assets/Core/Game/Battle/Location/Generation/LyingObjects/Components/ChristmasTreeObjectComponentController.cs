// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ChristmasTreeObjectComponentController
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerInventories;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ChristmasTreeObjectComponentController : LocationObjectModelComponentController<PlayerInventoryObjectComponentDescription>
    {
        private readonly ChristmasTreeContainer _container;
        private readonly IInventory _playerInventory;

        // PORTED_RVA: 0x4b0a414
        public ChristmasTreeObjectComponentController(BattleContext context, ILocationObjectContainer container, LocationObjectModel locationObject, PlayerInventoryObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
            _container = (ChristmasTreeContainer)_locationObjectContainer;
            _playerInventory = _context.Player.Get<PlayerInventoriesModel>("player_inventories").Get(componentDescription.Inventory).InventoryParts[0];
            _playerInventory.Changed += PlayerInventoryChanged;
        }

        // PORTED_RVA: 0x4b0a6e0
        protected override void OnInit()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4b0aa68
        private void PlayerInventoryChanged(IInventory inventory)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4b0a6e4
        private void UpdateView()
        {
            for (int i = 0; i < _playerInventory.Cells.Count; i++)
            {
                IInventoryCell cell = _playerInventory.Cells[i];
                if (cell.IsEmpty())
                {
                    _container.UpdateSlot("", i, 0);
                }
                else
                {
                    IInventoryStack stack = cell.Stack;
                    int grade = stack is DurabilityInventoryStack durabilityStack ? durabilityStack.Durability : 0;
                    _container.UpdateSlot(stack.Id, i, grade);
                }
            }
        }

        // PORTED_RVA: 0x4b0aa6c
        protected override void OnDispose()
        {
            _playerInventory.Changed -= PlayerInventoryChanged;
        }
    }
}
