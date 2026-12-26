// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityEquipAndInventoryLimitedStackReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityEquipAndInventoryLimitedStackReward : LimitedInventoryStackRewardBase
    {
        private readonly string _inventory;
        private readonly string _equip;

        // PORTED_RVA: 0x46e8ae4
        public EntityEquipAndInventoryLimitedStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "inventories");
            _equip = descrNode.GetString("equip", "equip");
        }

        // PORTED_RVA: 0x46e8bb4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories equips = GetInventories(entity, _equip);
            IInventories inventories = GetInventories(entity, _inventory);
            IInventoryStack stack = GetInventoryStack(entity, arguments);
            int initAmount = stack.GetAmount();
            int mergeAmount = CalcMergeAmountForEquips(equips, stack);
            IInventoryStack equipStack = stack.Clone();
            equipStack.SetAmount(0);
            if (mergeAmount != 0)
            {
                equipStack.SetAmount(mergeAmount);
                stack.ChangeAmount(-mergeAmount);
            }
            if (equipStack.GetAmount() != 0)
            {
                equips.Add(equipStack);
            }
            if (stack.GetAmount() <= 0)
            {
                return new LimitedInventoryStackRewardResult(Type, Stack, initAmount, 0);
            }

            List<IInventoryStack> stacks = new List<IInventoryStack> { stack };
            (bool isOverMaxAmount, int excessiveAmount) = InventoriesHelper.IsOverMaxAmount(stack, (int)Amount.Generate(entity, arguments));
            if (isOverMaxAmount)
            {
                stacks.AddRange(InventoriesHelper.GetAdditionalStacksOverMaxAmount(stack, excessiveAmount));
                stack.SetAmount(stack.DefaultMaxAmount());
            }

            int restAmount = 0;
            foreach (IInventoryStack s in stacks)
            {
                if (!inventories.Add(s).Result)
                {
                    restAmount += stack.GetAmount();
                }
            }
            return new LimitedInventoryStackRewardResult(Type, Stack, initAmount, restAmount);
        }

        // PORTED_RVA: 0x46e9440
        private IInventories GetInventories(IEntity entity, string inventoriesId)
        {
            return entity.Get<IInventories>(inventoriesId);
        }

        // PORTED_RVA: 0x46e94fc
        private int CalcMergeAmountForEquips(IInventories equips, IInventoryStack stack)
        {
            List<IInventoryCell> cells = equips.GetCellsByStackTag(stack.GetDescription().Tags);
            int freeSpace = 0;
            foreach (IInventoryCell cell in cells)
            {
                if (!cell.IsEmpty() && cell.Stack.Id == stack.Id)
                {
                    freeSpace += cell.Stack.DefaultMaxAmount() - cell.Stack.GetAmount();
                }
            }
            return Math.Min(freeSpace, stack.GetAmount());
        }
    }
}
