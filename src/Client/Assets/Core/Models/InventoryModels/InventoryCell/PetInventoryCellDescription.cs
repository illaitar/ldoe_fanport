using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class PetInventoryCellDescription : TagInventoryCellDescription
    {
        public string Perk { get; }

        public PetInventoryCellDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Perk = descrNode.GetString("perk", "");
        }
    }
}
