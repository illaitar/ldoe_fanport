// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.PetInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class PetInventoryStackDescription : InventoryStackDescription
    {
        // PORTED_RVA: 0x5d80c48
        public double Consumption { get; }

        // PORTED_RVA: 0x5d80c50
        public string Breed { get; }

        // PORTED_RVA: 0x5d80c58
        public string ChildStack { get; }

        // PORTED_RVA: 0x5d7b1ec
        public PetInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Consumption = descrNode.GetDouble("consumption", 0.0);
            Breed = descrNode.GetString("breed", "");
            ChildStack = descrNode.GetString("child_stack", "");
        }
    }
}
