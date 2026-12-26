// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogEnclosureViewRecord
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogEnclosureViewRecord
    {
        // PORTED_RVA: 0x4b728e4
        public IPetInventoryStack PetStack { get; }

        // PORTED_RVA: 0x4b728ec
        public DogEnclosureViewRecord(IPetInventoryStack petStack)
        {
            PetStack = petStack;
        }
    }
}
