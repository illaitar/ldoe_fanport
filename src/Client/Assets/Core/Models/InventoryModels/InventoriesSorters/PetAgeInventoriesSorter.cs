using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public class PetAgeInventoriesSorter : InventoriesSorter<int>
    {
        protected override Func<IInventoryStack, int> KeySelector => (IInventoryStack stack) => (stack is ChildPetInventoryStack) ? 1 : 0;

        public PetAgeInventoriesSorter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
