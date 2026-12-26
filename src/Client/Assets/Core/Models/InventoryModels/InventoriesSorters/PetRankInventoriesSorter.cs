using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public class PetRankInventoriesSorter : InventoriesSorter<int>
    {
        protected override Func<IInventoryStack, int> KeySelector => (IInventoryStack stack) => ((IPetInventoryStack)stack).Rank;

        public PetRankInventoriesSorter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
