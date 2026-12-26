// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DriveDurabilityInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DriveDurabilityInventoryStackDescription : DurabilityInventoryStackDescription
    {
        // PORTED_RVA: 0x5d7b374
        public IDictionary<string, float> SurfaceModifiers { get; }

        // PORTED_RVA: 0x5d7b37c
        public double DecreaseDistance { get; }

        // PORTED_RVA: 0x5d7b384
        public int DecreaseAmount { get; }

        // PORTED_RVA: 0x5d7b38c
        public DriveDurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DecreaseAmount = descrNode.GetInt("decrease_amount", 0);
            DecreaseDistance = descrNode.GetFloat("decrease_distance", 0f);
            SurfaceModifiers = descrNode.GetDictionaryStringFloat("surface_modifiers");
        }
    }
}
