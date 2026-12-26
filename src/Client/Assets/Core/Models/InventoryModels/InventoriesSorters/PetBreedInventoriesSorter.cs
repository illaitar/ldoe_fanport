using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;

namespace Assets.Core.Models.InventoryModels.InventoriesSorters
{
    public class PetBreedInventoriesSorter : InventoriesSorter<int>
    {
        protected override Func<IInventoryStack, int> KeySelector => (IInventoryStack stack) => References.Instance.DogBreeds.GetBreed(((IPetInventoryStack)stack).PetDescription.Breed).BreedNumber;

        public PetBreedInventoriesSorter(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
