using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class ItemInventoryCell : InventoryCell
    {
        private readonly ItemInventoryCellDescription _description;

        public ItemInventoryCell(IEntity entity, string id, int inventoryIndex, ItemInventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
            : base(entity, id, inventoryIndex, description, owned, initNode)
        {
            _description = description;
        }

        public override bool Check(IInventoryStack stack)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddObject("inventory_stack", stack);
            bool result = CheckPlaceStack(arguments) && stack.Id == _description.Item;
            arguments.Release();
            return result;
        }

        public override bool CheckRemove(IInventoryCell other)
        {
            return CanRemoveFromCell();
        }
    }
}
