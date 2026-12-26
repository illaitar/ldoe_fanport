// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.Cost.InventoryStackCostBase
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack.Cost
{
    public abstract class InventoryStackCostBase : TypedDescription, IInventoryStackCost, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5daa6dc, 0x5daa6e4
        public float Amount { get; private set; }

        // PORTED_RVA: 0x5daa6ec
        public InventoryStackCostBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Amount = descrNode.GetFloat("amount", 0f);
        }

        public abstract double GetAmount(IInventoryStack stack);
    }
}
