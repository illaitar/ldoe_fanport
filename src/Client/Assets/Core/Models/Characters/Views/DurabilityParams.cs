// PORTED_CLASS: Assets.Core.Models.Characters.Views.DurabilityParams
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Characters.Views
{
    public class DurabilityParams
    {
        public string Type;
        public IDurabilityInventoryStack Stack;
        public int OldAmount;
        public int NewAmount;

        // PORTED_RVA: 0x5e4e344
        public DurabilityParams()
        {
        }
    }
}
