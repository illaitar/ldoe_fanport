// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EntityEquipAndInventoryEmptyRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EntityEquipAndInventoryEmptyRequirement : InventoryRequirementBase
    {
        private readonly string _inventory;
        private readonly string _equip;

        // PORTED_RVA: 0x475ad1c
        public string Inventory => _inventory;

        // PORTED_RVA: 0x475ad24
        public string Equip => _equip;

        // PORTED_RVA: 0x475ac4c
        public EntityEquipAndInventoryEmptyRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _equip = descrNode.GetString("equip", "equip");
        }

        // PORTED_RVA: 0x475ad2c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventoryStack rewardStack = entity.Context.References.GetInventoryStack(_rewardStack, _rewardStackAmount);
            IInventories inventories = GetInventories(entity, _inventory);
            IInventories equips = GetInventories(entity, _equip);
            return CheckAddToQuickSlots(equips, rewardStack)
                || CheckFreeCellsCount(inventories, rewardStack)
                || CheckStackMerge(inventories, rewardStack)
                || CheckPriceFreeCell(inventories, rewardStack);
        }

        // PORTED_RVA: 0x475ae80
        private IInventories GetInventories(IEntity entity, string inventoriesId)
        {
            return entity.Get<IInventories>(inventoriesId);
        }

        // PORTED_RVA: 0x475af3c
        private bool CheckAddToQuickSlots(IInventories equips, IInventoryStack stack)
        {
            foreach (IInventoryCell cell in equips.GetCellsByStackTag(stack.GetDescription().Tags))
            {
                if (cell.Stack != null && cell.Stack.GetAmount() < equips.GetStackMaxAmountInCell(cell.Stack))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
