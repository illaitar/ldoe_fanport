using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors
{
    public class RemoveFuelBehaviour : FuelBehaviour
    {
        public RemoveFuelBehaviour(IDictionary<string, object> descrNode, IInventoryStack stack)
            : base(descrNode, stack)
        {
        }
    }
}
