using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class SimpleInventoryCell : InventoryCell
    {
        public SimpleInventoryCell(IEntity entity, string id, int inventoryIndex, InventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
            : base(entity, id, inventoryIndex, description, owned, initNode)
        {
        }

        public override bool Check(IInventoryStack stack)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddObject("inventory_stack", stack);
            bool result = CheckPlaceStack(arguments);
            arguments.Release();
            return result;
        }

        public override bool CheckRemove(IInventoryCell other)
        {
            return CanRemoveFromCell();
        }
    }
}
