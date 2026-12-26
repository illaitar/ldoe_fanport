// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PetRankAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PetRankAmount : Amount
    {
        // PORTED_RVA: 0x47dd190
        public PetRankAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47dd198
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            IEntity workbench = arguments.GetEntity("workbench");
            IInventories inventories = workbench.Get<IInventories>(arguments.GetString("inventories", string.Empty));
            int part = (int)arguments.GetLong("inventory_part", 0L);
            int cell = (int)arguments.GetLong("cell_index", 0L);
            return ((PetInventoryStack)inventories.InventoryParts[part].Cells[cell].Stack).Rank;
        }
    }
}
