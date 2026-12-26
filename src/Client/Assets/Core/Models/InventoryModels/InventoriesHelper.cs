using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.FrozenRewards;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.InventoryModels
{
    public static class InventoriesHelper
    {
        public static int GetDesireFreeCellsForReward(IEntity entity, IInventories inventories, IReward reward, int count, bool checkLimitedStackAmount = false, bool checkSingleStackAmount = false)
        {
            int num = 0;
            if (reward == null)
            {
                return num;
            }
            if (reward is CompositeReward compositeReward)
            {
                foreach (IReward subReward in compositeReward.Rewards)
                {
                    num += GetDesireFreeCellsForReward(entity, inventories, subReward, count, checkLimitedStackAmount, checkSingleStackAmount);
                }
            }
            else if (reward is FrozenReward frozenReward)
            {
                FrozenRewardOutcomeDescription outcome = frozenReward.GetOutcome(entity.Context.Player);
                num += GetDesireFreeCellsForReward(entity, inventories, outcome.Reward, count, checkLimitedStackAmount, checkSingleStackAmount);
            }
            else if (reward is FrozenRewardFirst frozenRewardFirst)
            {
                FrozenRewardOutcomeDescription outcome = frozenRewardFirst.GetOutcome(entity.Context.Player);
                num += GetDesireFreeCellsForReward(entity, inventories, outcome.Reward, count, checkLimitedStackAmount, checkSingleStackAmount);
            }
            else if (reward is RepeatedReward repeatedReward)
            {
                int repeatCount = (int)repeatedReward.Amount.Generate(entity);
                num += GetDesireFreeCellsForReward(entity, inventories, repeatedReward.Reward, repeatCount * count, checkLimitedStackAmount, checkSingleStackAmount);
            }
            else if (reward is LimitedInventoryStackReward limitedReward)
            {
                int amount = checkLimitedStackAmount ? ((int)limitedReward.Amount.Generate(entity) * count) : count;
                num += GetCountNecessaryFreeCellsForStack(entity, inventories, limitedReward.Stack, amount);
            }
            else if (reward is CreateKittenBoxReward kittenBoxReward)
            {
                int amount = (int)kittenBoxReward.Amount.Generate(entity) * count;
                num += GetCountNecessaryFreeCellsForStack(entity, inventories, kittenBoxReward.StackId, amount);
            }
            else if (reward is WeaponPresetStackReward || reward is DurabilityInventoryStackReward || reward is SingleInventoryStackReward || reward is RequirementElseReward)
            {
                if (reward is RequirementElseReward requirementElseReward)
                {
                    int rewardCells = GetDesireFreeCellsForReward(entity, inventories, requirementElseReward.Reward as SingleInventoryStackReward, count, checkLimitedStackAmount, checkSingleStackAmount);
                    int elseCells = GetDesireFreeCellsForReward(entity, inventories, requirementElseReward.ElseReward as SingleInventoryStackReward, count, checkLimitedStackAmount, checkSingleStackAmount);
                    num += Math.Max(rewardCells, elseCells);
                }
                else if (reward is SingleInventoryStackReward singleReward)
                {
                    if (checkSingleStackAmount)
                    {
                        int amount = (int)singleReward.Amount.Generate(entity) * count;
                        num += GetCountNecessaryFreeCellsForStack(entity, inventories, singleReward.Stack, amount);
                    }
                    else if (entity.Context.References.GetInventoryStack(singleReward.Stack, 1).GetDescription().Tags.Contains("backpack"))
                    {
                        Player player = entity as Player;
                        if (!player.Character.Equip.InventoryParts[0].Cells[1].IsEmpty())
                        {
                            num += count;
                        }
                    }
                }
                else
                {
                    num += count;
                }
            }
            return num;
        }

        public static int GetDesireMaxCountForReward(IEntity entity, IInventories inventories, IReward reward)
        {
            int num = 0;
            if (reward == null)
            {
                return num;
            }
            if (reward is CompositeReward compositeReward)
            {
                foreach (IReward subReward in compositeReward.Rewards)
                {
                    num += GetDesireMaxCountForReward(entity, inventories, subReward);
                }
            }
            else if (reward is RepeatedReward repeatedReward)
            {
                num += GetDesireMaxCountForReward(entity, inventories, repeatedReward.Reward);
            }
            else if (reward is LimitedInventoryStackReward limitedReward)
            {
                InventoryStackDescription inventoryStackDescription = ((Player)entity).References.InventoryStacks[limitedReward.Stack];
                IInventoryStack inventoryStack = FactoryManager.Factory.Build<IInventoryStack>(
                    inventoryStackDescription.Type,
                    new object[] { limitedReward.Stack, inventoryStackDescription, EmptyRaw.Default });
                inventoryStack.SetAmount(1);
                num += inventories.StackAmountFreeSpace(inventoryStack);
            }
            else if (reward is WeaponPresetStackReward || reward is DurabilityInventoryStackReward || reward is SingleInventoryStackReward || reward is RequirementElseReward)
            {
                num += inventories.FreeCellsCount();
                if (reward is RequirementElseReward requirementElseReward)
                {
                    int rewardCount = GetDesireMaxCountForReward(entity, inventories, requirementElseReward.Reward as SingleInventoryStackReward);
                    int elseCount = GetDesireMaxCountForReward(entity, inventories, requirementElseReward.ElseReward as SingleInventoryStackReward);
                    num += Math.Max(rewardCount, elseCount);
                }
                else if (reward is SingleInventoryStackReward singleReward)
                {
                    if (entity.Context.References.GetInventoryStack(singleReward.Stack, 1).GetDescription().Tags.Contains("backpack"))
                    {
                        Player player = entity as Player;
                        if (player.Character.Equip.InventoryParts[0].Cells[1].IsEmpty())
                        {
                            num++;
                        }
                    }
                }
                else
                {
                    num += inventories.FreeCellsCount();
                }
            }
            return num;
        }

        public static int GetDesireMaxCountWithMergeForReward(IEntity entity, IInventories inventories, IReward reward)
        {
            int num = 0;
            if (reward == null)
            {
                return num;
            }
            if (reward is CompositeReward compositeReward)
            {
                foreach (IReward subReward in compositeReward.Rewards)
                {
                    num += GetDesireMaxCountWithMergeForReward(entity, inventories, subReward);
                }
            }
            else if (reward is RepeatedReward repeatedReward)
            {
                num += GetDesireMaxCountWithMergeForReward(entity, inventories, repeatedReward.Reward);
            }
            else if (reward is LimitedInventoryStackReward limitedReward)
            {
                InventoryStackDescription inventoryStackDescription = ((Player)entity).References.InventoryStacks[limitedReward.Stack];
                IInventoryStack inventoryStack = FactoryManager.Factory.Build<IInventoryStack>(
                    inventoryStackDescription.Type,
                    new object[] { limitedReward.Stack, inventoryStackDescription, EmptyRaw.Default });
                inventoryStack.SetAmount(1);
                if (inventories.GetStackMaxAmountInCell(inventoryStack) > 1)
                {
                    num += GetMaxAmountForStack(inventories, inventoryStack);
                }
            }
            return num;
        }

        public static int GetDesireMaxCountForMergeReward(IEntity entity, IInventories inventories, IReward reward)
        {
            int num = 0;
            if (reward == null)
            {
                return num;
            }
            if (reward is CompositeReward compositeReward)
            {
                foreach (IReward subReward in compositeReward.Rewards)
                {
                    num += GetDesireMaxCountForMergeReward(entity, inventories, subReward);
                }
            }
            else if (reward is RepeatedReward repeatedReward)
            {
                num += GetDesireMaxCountForMergeReward(entity, inventories, repeatedReward.Reward);
            }
            else if (reward is LimitedInventoryStackReward limitedReward)
            {
                InventoryStackDescription inventoryStackDescription = ((Player)entity).References.InventoryStacks[limitedReward.Stack];
                IInventoryStack inventoryStack = FactoryManager.Factory.Build<IInventoryStack>(
                    inventoryStackDescription.Type,
                    new object[] { limitedReward.Stack, inventoryStackDescription, EmptyRaw.Default });
                inventoryStack.SetAmount(1);
                num += inventories.GetStackMaxAmountInCell(inventoryStack);
            }
            else if (reward is WeaponPresetStackReward || reward is DurabilityInventoryStackReward || reward is SingleInventoryStackReward || reward is RequirementElseReward)
            {
                num++;
            }
            return num;
        }

        public static int GetCountNecessaryFreeCellsForStack(IEntity entity, IInventories inventories, string stackId, int amountItemsInStack)
        {
            int maxAmountInStack = GetMaxAmountInStack(entity, stackId);
            int num = amountItemsInStack / maxAmountInStack;
            int remainder = amountItemsInStack % maxAmountInStack;
            if (remainder > 0)
            {
                IInventoryStack inventoryStack = entity.Context.References.GetInventoryStack(stackId, remainder);
                if (!CheckRewardStackMerge(inventories, inventoryStack))
                {
                    num++;
                }
            }
            return num;
        }

        public static ValueTuple<bool, int> IsOverMaxAmount(IInventoryStack stack, int initialAmount)
        {
            if (stack.DefaultMaxAmount() == 1)
            {
                int excessive = initialAmount - 1;
                return new ValueTuple<bool, int>(excessive > 0, excessive);
            }
            int diff = stack.GetAmount() - stack.DefaultMaxAmount();
            if (diff > 0)
            {
                return new ValueTuple<bool, int>(true, diff);
            }
            return new ValueTuple<bool, int>(false, 0);
        }

        public static IEnumerable<IInventoryStack> GetAdditionalStacksOverMaxAmount(IInventoryStack originalStack, int excessiveAmount)
        {
            List<IInventoryStack> list = new List<IInventoryStack>();
            int maxAmount = originalStack.DefaultMaxAmount();
            int stacksCount = (int)Math.Ceiling((float)excessiveAmount / (float)maxAmount);
            for (int i = 0; i < stacksCount; i++)
            {
                IInventoryStack stack = originalStack.Clone();
                int amount = Math.Min(excessiveAmount, maxAmount);
                stack.SetAmount(amount);
                list.Add(stack);
                excessiveAmount -= amount;
            }
            return list;
        }

        private static int GetMaxAmountInStack(IEntity entity, string stackId)
        {
            return entity.Context.References.GetInventoryStack(stackId, 1).DefaultMaxAmount();
        }

        private static bool CheckRewardStackMerge(IInventories inventories, IInventoryStack stack)
        {
            if (!inventories.CheckTheInteraction(stack))
            {
                return false;
            }
            foreach (IInventoryCell cell in inventories.Cells)
            {
                if (cell.Check(stack) && !cell.IsEmpty() && cell.Stack.Id == stack.Id)
                {
                    if (inventories.GetStackMaxAmountInCell(cell.Stack) - cell.Stack.GetAmount() >= stack.GetAmount())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static int GetMaxAmountForStack(IInventories inventories, IInventoryStack stack)
        {
            if (!inventories.CheckTheInteraction(stack))
            {
                return 0;
            }
            int num = 0;
            foreach (IInventoryCell cell in inventories.Cells)
            {
                if (cell.Check(stack) && !cell.IsEmpty() && cell.Stack.Id == stack.Id)
                {
                    num += inventories.GetStackMaxAmountInCell(cell.Stack) - cell.Stack.GetAmount();
                }
            }
            return num;
        }
    }
}
