using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors
{
    public class AddFuelBehaviour : FuelBehaviour
    {
        public AddFuelBehaviour(IDictionary<string, object> descrNode, IInventoryStack stack)
            : base(descrNode, stack)
        {
        }
    }
}
