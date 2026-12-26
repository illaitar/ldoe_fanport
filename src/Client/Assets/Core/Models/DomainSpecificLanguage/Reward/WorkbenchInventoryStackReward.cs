// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WorkbenchInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public abstract class WorkbenchInventoryStackReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x47387cc
        protected WorkbenchInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x690f1b4
        protected T GetInventoryStack<T>(IArguments arguments) where T : IInventoryStack
        {
            IEntity workbench = arguments.GetEntity("workbench");
            string inventoriesKey = arguments.GetString("inventories", string.Empty);
            IInventories inventories = workbench.Get<IInventories>(inventoriesKey);
            int inventoryPart = (int)arguments.GetLong("inventory_part", 0L);
            int cellIndex = (int)arguments.GetLong("cell_index", 0L);
            return (T)inventories.InventoryParts[inventoryPart].Cells[cellIndex].Stack;
        }
    }
}
