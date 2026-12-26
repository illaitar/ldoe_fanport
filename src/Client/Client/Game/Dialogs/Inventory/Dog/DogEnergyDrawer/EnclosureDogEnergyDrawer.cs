// PORTED_CLASS: Client.Game.Dialogs.Inventory.Dog.DogEnergyDrawer.EnclosureDogEnergyDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Pets;
using Assets.Core.Models.Resources;

namespace Client.Game.Dialogs.Inventory.Dog.DogEnergyDrawer
{
    public class EnclosureDogEnergyDrawer : IEnergyDrawer
    {
        // PORTED_RVA: 0x524b358
        public void DrawEnergy(DogDialogContainer container, CharacterModel dogModel, LimitedResource dogEnergyResource, bool isAnimated)
        {
            (IDurabilityInventoryStack equipStack, double maxBoost) = DogEnergyCalculator.GetEnergyEquipStack(dogModel, dogModel.Context.References);
            double baseMax = dogEnergyResource.Description.MaxAmount.GetValue();
            double decrease = DogEnergyCalculator.GetEnergyDecrease(equipStack, maxBoost);
            float maxAmount = (float)(baseMax + maxBoost);
            float amount = (float)(maxAmount - decrease);
            container.SetEnergy(amount, maxAmount, (float)decrease / maxAmount, isAnimated);
        }

        // PORTED_RVA: 0x524b430
        public EnclosureDogEnergyDrawer()
        {
        }
    }
}
