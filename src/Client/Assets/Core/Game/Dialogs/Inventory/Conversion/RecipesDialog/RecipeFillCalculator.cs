// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog.RecipeFillCalculator
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog
{
    public class RecipeFillCalculator
    {
        private readonly IWorkbench _workbench;
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly IEntity _player;
        private readonly References _references;
        private readonly int _priceOffset;
        private readonly List<string> _displayedRecipeIds;

        public bool ShowFirstItemAsResult
        {
            // PORTED_RVA: 0x513a668
            get => _priceOffset > 0;
        }

        private IInventories Input
        {
            // PORTED_RVA: 0x513f3b8
            get => _workbench.InputInventories;
        }

        // PORTED_RVA: 0x5136938
        public RecipeFillCalculator(
            IWorkbench workbench,
            IInventoriesGetter inventoriesGetter,
            IEntity player,
            References references,
            int priceOffset,
            List<string> displayedRecipeIds = null)
        {
            _workbench = workbench;
            _inventoriesGetter = inventoriesGetter;
            _player = player;
            _references = references;
            _displayedRecipeIds = displayedRecipeIds;
            _priceOffset = priceOffset;
        }

        // PORTED_RVA: 0x513ae60
        public IWorkbenchRecipeDescription FindCurrentInputRecipe()
        {
            if (_workbench.Recipe != null && (_displayedRecipeIds == null || _displayedRecipeIds.Contains(_workbench.Recipe.Id)))
            {
                return _workbench.Recipe;
            }

            if (Input.IsEmpty())
            {
                return null;
            }

            IEnumerable<string> recipeIds = _displayedRecipeIds ?? (IEnumerable<string>)_workbench.Description.Recipes.Keys;
            foreach (string id in recipeIds.Where(id => _references.WorkbenchRecipes.ContainsKey(id)).OrderByDescending(id => _references.WorkbenchRecipes[id].Price.Count))
            {
                IWorkbenchRecipeDescription recipe = _references.WorkbenchRecipes[id];
                if (!recipe.CheckVisibility(_player))
                {
                    continue;
                }

                bool matches = true;
                for (int i = _priceOffset; i < recipe.Price.Count; i++)
                {
                    if (!Input.Contains(recipe.Price[i].Item1))
                    {
                        matches = false;
                        break;
                    }
                }

                if (matches)
                {
                    return recipe;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x513e460
        public bool CheckInputHasFullPrice(IWorkbenchRecipeDescription recipe)
        {
            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                if (Input.GetStackAmount(itemId) < amount.GetValue())
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x513d6ec
        public int GetMinCompletedSets(IWorkbenchRecipeDescription recipe)
        {
            int minSets = int.MaxValue;
            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                int needed = amount.GetValue();
                if (needed > 0)
                {
                    int inInput = Input.GetStackAmount(itemId);
                    minSets = Math.Min(minSets, inInput / needed);
                }
            }
            return minSets == int.MaxValue ? 0 : minSets;
        }

        // PORTED_RVA: 0x513d090
        public bool CanFillNextRecipe(IWorkbenchRecipeDescription recipe)
        {
            int completedSets = GetMinCompletedSets(recipe);
            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                int needed = amount.GetValue() * (completedSets + 1) - Input.GetStackAmount(itemId);
                if (needed > 0 && GetTotalAvailable(recipe, itemId) - Input.GetStackAmount(itemId) < needed)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x513d34c
        public bool CheckInputHasSpace(IWorkbenchRecipeDescription recipe)
        {
            int completedSets = GetMinCompletedSets(recipe);
            List<(string, int)> stacks = new List<(string, int)>();
            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                int needed = amount.GetValue() * (completedSets + 1) - Input.GetStackAmount(itemId);
                if (needed > 0)
                {
                    stacks.Add((itemId, needed));
                }
            }
            return stacks.Count == 0 || Input.CheckAddStacks(stacks);
        }

        // PORTED_RVA: 0x513dda8
        public int GetMaxCycles(IWorkbenchRecipeDescription recipe)
        {
            int maxItems = recipe.Price.Count - _priceOffset;
            int[] costs = new int[maxItems];
            int[] existingCapacity = new int[maxItems];
            int[] maxPerCell = new int[maxItems];
            int count = 0;
            int high = int.MaxValue;

            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                int cost = amount.GetValue();
                if (cost > 0)
                {
                    int totalAvailable = GetTotalAvailable(recipe, itemId);
                    high = Math.Min(high, totalAvailable / cost);
                    IInventoryStack stack = _references.GetInventoryStack(itemId);
                    int stackMax = Input.GetStackMaxAmountInCell(stack);
                    costs[count] = cost;
                    maxPerCell[count] = stackMax;
                    int currentAmount = Input.GetStackAmount(itemId);
                    int freeSpace = Input.StackAmountFreeSpace(stack);
                    int freeCells = Input.FreeCellsCount(stack);
                    existingCapacity[count] = freeSpace + currentAmount - freeCells * stackMax;
                    count++;
                }
            }

            if (high == int.MaxValue)
            {
                return 0;
            }

            int totalFreeCells = Input.FreeCellsCount();
            if (high < 1)
            {
                return 0;
            }

            int low = 0;
            while (low < high)
            {
                int mid = (low + high + 1) / 2;
                int cellsNeeded = 0;
                bool fits = true;
                for (int i = 0; i < count; i++)
                {
                    int overflow = costs[i] * mid - existingCapacity[i];
                    if (overflow > 0)
                    {
                        cellsNeeded += (overflow + maxPerCell[i] - 1) / maxPerCell[i];
                        if (cellsNeeded > totalFreeCells)
                        {
                            fits = false;
                            break;
                        }
                    }
                }

                if (fits)
                {
                    low = mid;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return low;
        }

        // PORTED_RVA: 0x513ebcc
        public void FillWorkbenchInput(IWorkbenchRecipeDescription recipe)
        {
            int completedSets = GetMinCompletedSets(recipe);
            for (int i = _priceOffset; i < recipe.Price.Count; i++)
            {
                (string itemId, IntPrivate amount) = recipe.Price[i];
                int needed = amount.GetValue() * (completedSets + 1) - Input.GetStackAmount(itemId);
                if (needed > 0)
                {
                    TransferItem(recipe, itemId, needed);
                }
            }
        }

        // PORTED_RVA: 0x513f45c
        private int GetTotalAvailable(IWorkbenchRecipeDescription recipe, string itemId)
        {
            int total = Input.GetStackAmount(itemId);
            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(_player))
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                foreach (IInventoryStack stack in context.Inventories.GetStacksById(itemId))
                {
                    if (recipe.CheckInput(_references, stack))
                    {
                        total += stack.GetAmount();
                    }
                }
            }
            return total;
        }

        // PORTED_RVA: 0x513fbf4
        private void TransferItem(IWorkbenchRecipeDescription recipe, string itemId, int needed)
        {
            foreach (CommonInventoriesContext context in _inventoriesGetter.GetInventories(_player))
            {
                if (context.Inventories == null)
                {
                    continue;
                }

                IInventoryStack[] stacks = context.Inventories.GetStacksById(itemId).ToArray();
                foreach (IInventoryStack stack in stacks)
                {
                    if (!recipe.CheckInput(_references, stack))
                    {
                        continue;
                    }

                    int take = Math.Min(needed, stack.GetAmount());
                    if (take <= 0)
                    {
                        continue;
                    }

                    IInventoryStack clone = stack.Clone();
                    clone.ChangeAmount(take - clone.GetAmount());
                    InventoriesAddInfo addInfo = Input.Add(clone);
                    if (addInfo.AddedCount > 0)
                    {
                        if (addInfo.AddedCount < stack.GetAmount())
                        {
                            context.Inventories.RemoveStackAmount(itemId, addInfo.AddedCount);
                        }
                        else
                        {
                            context.Inventories.RemoveStack(stack);
                        }
                    }

                    needed -= addInfo.AddedCount;
                    if (needed <= 0)
                    {
                        return;
                    }
                }
            }
        }
    }
}
