// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStackDescription
using System.Collections.Generic;
using Assets.Core.Models.Resources.Description;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class ChildPetInventoryStackDescription : PetInventoryStackDescription
    {
        // PORTED_RVA: 0x5d7b0dc
        public IResourceDescription GrowthPoints { get; }

        // PORTED_RVA: 0x5d7b0e4
        public string PetStack { get; }

        // PORTED_RVA: 0x5d7b0ec
        public ChildPetInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GrowthPoints = BuildTypedDescription<IResourceDescription>("growth_points", descrNode.GetNode("growth_points"));
            PetStack = descrNode.GetString("pet_stack", "");
        }
    }
}
