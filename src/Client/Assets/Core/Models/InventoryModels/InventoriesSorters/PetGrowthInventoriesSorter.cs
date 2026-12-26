using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public class PetGrowthInventoriesSorter : InventoriesSorter<double>
    {
        protected override Func<IInventoryStack, double> KeySelector => (IInventoryStack stack) => (stack is ChildPetInventoryStack childPetInventoryStack) ? childPetInventoryStack.GrowthPoints.GetAmount() : 0.0;

        public PetGrowthInventoriesSorter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
