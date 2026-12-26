// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.FishInventoryStack
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class FishInventoryStack : LimitedInventoryStack
    {
        // PORTED_RVA: 0x5d7ccb0
        public FishInventoryStackDescription FishDescription { get; }

        // PORTED_RVA: 0x5d7ccb8
        public FishInventoryStack(string id, FishInventoryStackDescription description, IDictionary<string, object> initNode)
            : base(id, description, initNode)
        {
            FishDescription = description;
        }

        // PORTED_RVA: 0x5d7cde4
        protected override IInventoryStack CreateStack(IDictionary<string, object> rawData)
        {
            FishInventoryStack stack = new FishInventoryStack(Description.Id, FishDescription, rawData);
            stack.ChangeAmount(GetAmount());
            return stack;
        }
    }
}
