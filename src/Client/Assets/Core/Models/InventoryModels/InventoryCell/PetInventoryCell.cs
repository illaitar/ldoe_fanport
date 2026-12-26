using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class PetInventoryCell : EquipInventoryCell
    {
        private readonly PetInventoryCellDescription _description;

        public PetInventoryCell(IEntity entity, string id, int inventoryIndex, PetInventoryCellDescription description, bool owned, IDictionary<string, object> initNode)
            : base(entity, id, inventoryIndex, description, owned, initNode)
        {
            _description = description;
        }

        public override bool Check(IInventoryStack stack)
        {
            IPetInventoryStack petInventoryStack = (IPetInventoryStack)stack;
            if (!base.Check(stack))
            {
                return false;
            }
            if (string.IsNullOrEmpty(_description.Perk))
            {
                return true;
            }
            return petInventoryStack.ContainsPerk(_description.Perk);
        }

        private IArguments GetArguments(PetInventoryStack petInventoryStack)
        {
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("pet_breed", petInventoryStack.Description.Breed);
            return arguments;
        }
    }
}
