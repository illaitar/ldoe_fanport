// PORTED_CLASS: Client.Game.Dialogs.Inventory.Dog.DogEnergyDrawer.OutdoorDogEnergyDrawer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;

namespace Client.Game.Dialogs.Inventory.Dog.DogEnergyDrawer
{
    public class OutdoorDogEnergyDrawer : IEnergyDrawer
    {
        // PORTED_RVA: 0x524b438
        public void DrawEnergy(DogDialogContainer container, CharacterModel dogModel, LimitedResource dogEnergyResource, bool isAnimated)
        {
            float amount = (float)dogEnergyResource.GetAmount();
            float maxAmount = dogEnergyResource.Maximum;
            double decrease = dogEnergyResource.DecreaseAmount;
            container.SetEnergy(amount, maxAmount, (float)decrease / dogEnergyResource.Maximum, isAnimated);
        }

        // PORTED_RVA: 0x524b4d4
        public OutdoorDogEnergyDrawer()
        {
        }
    }
}
