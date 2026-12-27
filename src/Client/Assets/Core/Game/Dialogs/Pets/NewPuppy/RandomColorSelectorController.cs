// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.NewPuppy.RandomColorSelectorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PetColor.View;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.NewPuppy
{
    public class RandomColorSelectorController : ControllerBase
    {
        public RandomColorSelectorContainer Container;
        private GameManager _manager;

        // PORTED_RVA: 0x4eeeb4c
        public void Init(GameManager manager, ChildPetInventoryStack stack)
        {
            Container.Root.SetSafeActive(true);
            _manager = manager;
            int index = 0;
            foreach (KeyValuePair<string, PetColorViewDescription> pair in manager.References.PetColorsView)
            {
                if (pair.Value.Breed == stack.Description.Breed)
                {
                    Container.ColorSetControllers[index].gameObject.SetSafeActive(true);
                    Container.ColorSetControllers[index].Init(_manager, pair.Key, manager.References.PetColors[pair.Key].IsRare);
                    if (stack.Color == pair.Key)
                    {
                        Container.ColorSetControllers[index].SetSelected();
                    }
                    index++;
                }
            }

            while (index < Container.ColorSetControllers.Count)
            {
                Container.ColorSetControllers[index].gameObject.SetSafeActive(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4eeff68
        public override void Dispose()
        {
            Container.Root.SetSafeActive(false);
            foreach (ColorSelectorItemController controller in Container.ColorSetControllers)
            {
                controller.Dispose();
            }
        }

        // PORTED_RVA: 0x4ef00bc
        public RandomColorSelectorController()
        {
        }
    }
}
