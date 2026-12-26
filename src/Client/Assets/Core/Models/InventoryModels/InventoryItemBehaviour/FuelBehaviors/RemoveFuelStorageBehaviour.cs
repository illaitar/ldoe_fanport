using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour.FuelBehaviors
{
    public class RemoveFuelStorageBehaviour : ChangeFuelStorageBehaviour
    {
        public RemoveFuelStorageBehaviour(IDictionary<string, object> descrNode, IInventoryStack stack)
            : base(descrNode, stack)
        {
        }
    }
}
