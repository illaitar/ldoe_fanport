using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class TagInventoryCell : InventoryCell
    {
        private readonly TagInventoryCellDescription _description;

        public string Tag => _description.Tag;

        public TagInventoryCell(IEntity entity, string id, int inventoryIndex, TagInventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
            : base(entity, id, inventoryIndex, description, owned, initNode)
        {
            _description = description;
        }

        public override int GetPriority(string stackId)
        {
            if (IsEmpty())
            {
                return _description.EmptyPriority;
            }
            if (CheckToStack(stackId))
            {
                return _description.NotFullPriority;
            }
            return _description.FullPriority;
        }

        public override bool Check(IInventoryStack stack)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddObject("inventory_stack", stack);
            bool result = CheckPlaceStack(arguments)
                && stack.GetDescription().Tags.Contains(_description.Tag)
                && _description.Writable;
            arguments.Release();
            return result;
        }

        public override bool CheckRemove(IInventoryCell other)
        {
            return CanRemoveFromCell();
        }
    }
}
