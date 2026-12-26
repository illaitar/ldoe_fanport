// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.CatData
using System.Collections.Generic;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class CatData
    {
        public string Name;
        public int Gender;
        public int Breed;
        public int Color;
        public int Experience;
        public List<string> Rewards;

        // PORTED_RVA: 0x5d798fc
        public CatData()
        {
        }
    }
}
