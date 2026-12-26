// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.StackIdRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class StackIdRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _stack;

        // PORTED_RVA: 0x4778b5c
        public StackIdRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = global::Extensions.RawNodeExtension.GetString(descrNode, "stack", string.Empty);
        }

        // PORTED_RVA: 0x4778c0c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (arguments == null)
            {
                return false;
            }

            string inventoryId = arguments.GetString("inventory_id", string.Empty);
            global::Assets.Core.Models.InventoryModels.IInventories inventories = GetInventories(entity, inventoryId);
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = inventories.InventoryParts[(int)arguments.GetLong("part_id")].Cells[(int)arguments.GetLong("cell_id")];
            if (cell.IsEmpty())
            {
                return false;
            }

            return cell.Stack.GetDescription().Id == _stack;
        }

        // PORTED_RVA: 0x47790c4
        private global::Assets.Core.Models.InventoryModels.IInventories GetInventories(global::Assets.Core.Models.Entity.IEntity entity, string id)
        {
            return entity.Get<global::Assets.Core.Models.InventoryModels.IInventories>(id);
        }
    }
}
