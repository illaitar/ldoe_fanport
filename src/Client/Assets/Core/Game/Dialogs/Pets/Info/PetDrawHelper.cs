// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetDrawHelper
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Pets.Breeds;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public static class PetDrawHelper
    {
        // PORTED_RVA: 0x6799c28
        public static T GetPetUiController<T>(
            GameManager manager,
            IPetInventoryStack petStack,
            Transform petRoot,
            bool undefinedGenderColor = false)
            where T : PetUiController
        {
            IDogBreedDescription breed = manager.References.DogBreeds.GetBreed(petStack.PetDescription.Breed);
            string controllerId = breed.GetUiControllerId(petStack.Type);
            T uiController = manager.CacheManager.Take<T>(CacheType.Object, controllerId);
            uiController.CachedTransform.SetParent(petRoot, false);
            uiController.SetLayer(petRoot.gameObject.layer);
            uiController.CachedTransform.localPosition += breed.GetUiControllerOffset(petStack.Type);
            uiController.Init(petStack, manager, undefinedGenderColor);
            return uiController;
        }
    }
}
