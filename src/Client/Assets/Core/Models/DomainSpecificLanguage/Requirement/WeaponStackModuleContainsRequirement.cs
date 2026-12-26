// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.WeaponStackModuleContainsRequirement
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class WeaponStackModuleContainsRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _inventory;
        private readonly int _part;
        private readonly int _cell;
        private readonly string _module;

        // PORTED_RVA: 0x477f400
        public WeaponStackModuleContainsRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = global::Extensions.RawNodeExtension.GetString(descrNode, "inventory", "inventories");
            _part = global::Extensions.RawNodeExtension.GetInt(descrNode, "part", 0);
            _cell = global::Extensions.RawNodeExtension.GetInt(descrNode, "cell", 0);
            _module = global::Extensions.RawNodeExtension.GetString(descrNode, "module", string.Empty);
        }

        // PORTED_RVA: 0x477f564
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (arguments?.GetObject("weapon_inventory_stack_prepared") is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack preparedStack)
            {
                return preparedStack.Slots.Any(module => module.Value.CurrentModule.Id == _module);
            }

            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell = GetCell(entity);
            if (!cell.IsEmpty() && cell.Stack is global::Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStack stack)
            {
                return stack.Slots.Any(module => module.Value.CurrentModule.Id == _module);
            }

            return false;
        }

        // PORTED_RVA: 0x477f808
        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell GetCell(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return entity.Get<global::Assets.Core.Models.InventoryModels.IInventories>(_inventory).InventoryParts[_part].Cells[_cell];
        }
    }
}
