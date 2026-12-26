// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.KitchenWorkbench
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.CookingWorkbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public class KitchenWorkbench : Workbench<KitchenWorkbenchDescription>
    {
        private readonly string[] _lastIngredients;
        private readonly IDictionary<string, int> _lastPaidPrice;
        private double _cookingEndTs;
        private double _cookingTime;
        private string _lastRecipeId;
        private string _spiceStackId;

        // PORTED_RVA: 0x5e847f8
        public double CookingEndTs => _cookingEndTs;

        // PORTED_RVA: 0x5e84800
        public double CookingTime => _cookingTime;

        // PORTED_RVA: 0x5e84808
        public string[] LastIngredients => _lastIngredients;

        // PORTED_RVA: 0x5e84810
        public string LastRecipeId => _lastRecipeId;

        // PORTED_RVA: 0x5e84818
        public string SpiceStackId => _spiceStackId;

        // PORTED_RVA: 0x5e84820
        public KitchenWorkbench(string guid, EntityContext context, KitchenWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            List<string> lastIngredientsList = initNode.GetStringList("last_ingredients");
            _lastIngredients = new string[description.InputCellsAmount];
            for (int i = 0; i < _lastIngredients.Length && i < lastIngredientsList.Count; i++)
            {
                _lastIngredients[i] = lastIngredientsList[i];
            }
            _lastPaidPrice = initNode.GetDictionaryStringInt("last_paid_price");
            _lastRecipeId = initNode.GetString("last_recipe");
            _spiceStackId = initNode.GetString("spice_stack");
            _cookingEndTs = initNode.GetDouble("cooking_end_ts", 0.0);
            _cookingTime = initNode.GetDouble("cooking_time", 0.0);
        }

        // PORTED_RVA: 0x5e84adc
        public void ClearKitchen()
        {
            _outputInventories.ClearCells();
            for (int i = 0; i < _lastIngredients.Length; i++)
            {
                _lastIngredients[i] = string.Empty;
            }
            _lastPaidPrice.Clear();
            CallChanged();
        }

        // PORTED_RVA: 0x5e84c90
        protected override double GetSkipPriceAmount()
        {
            return (int)Recipe.SkipTimer.Generate(Math.Max(_cookingEndTs - _tsNow.Now, 0.0));
        }

        // PORTED_RVA: 0x5e84ea4
        public override async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            bool result = await Complete(Context.Player);
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x5e84f6c
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5e84f70
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (Working && _tsNow.Now >= _cookingEndTs)
            {
                return await Complete(player);
            }
            return true;
        }

        // PORTED_RVA: 0x5e85058
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5e8505c
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5e85060
        private async IAwaiter<bool> Complete(IEntity player)
        {
            IWorkbenchRecipeDescription recipe = Recipe;
            await Clear();
            recipe?.AwardRecipe(this, player, player.Context.Arguments);
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x5e85148
        public async IAwaiter<bool> StartCook(IEntity player)
        {
            ClearKitchen();
            _lastRecipeId = GetRecipe(player);
            SetRecipe(Context.References.WorkbenchRecipes[_lastRecipeId]);
            _cookingTime = GetCookingTime();
            _cookingEndTs = _tsNow.Now + _cookingTime;
            foreach ((string itemId, IntPrivate amount) in Recipe.Price)
            {
                int addAmount = amount.GetValue();
                _lastPaidPrice[itemId] = _lastPaidPrice.TryGetValue(itemId, out int current) ? current + addAmount : addAmount;
            }
            List<IInventoryCell> cells = _inputInventories.InventoryParts[0].Cells;
            for (int i = 0; i < cells.Count; i++)
            {
                IInventoryCell cell = cells[i];
                if (!cell.IsEmpty())
                {
                    _lastIngredients[i] = cell.Stack.GetDescription().Id;
                    cell.Clear();
                }
                else
                {
                    _lastIngredients[i] = string.Empty;
                }
            }
            await TryToStartWork(Recipe);
            return true;
        }

        // PORTED_RVA: 0x5e85230
        private string GetRecipe(IEntity player)
        {
            global::Client.Models.References.References references = player.Context.References;
            CookingRulesDescription cookingRules = references.CookingRules;
            Dictionary<string, IWorkbenchRecipeDescription> workbenchRecipes = references.WorkbenchRecipes;
            Dictionary<string, int> priceDict = new Dictionary<string, int>(_inputInventories.InventoryParts[0].Cells.Count);
            List<InventoryStackDescription> inputStacks = new List<InventoryStackDescription>();
            foreach (IInventoryCell cell in _inputInventories.InventoryParts[0].Cells)
            {
                if (!cell.IsEmpty())
                {
                    inputStacks.Add(cell.Stack.GetDescription());
                }
            }
            FilterStacksByGrade(references, inputStacks);
            foreach (string recipeId in _description.CookingRecipes)
            {
                priceDict.Clear();
                IWorkbenchRecipeDescription recipe = workbenchRecipes[recipeId];
                if (recipe.Price.Count != inputStacks.Count)
                {
                    continue;
                }
                FillPriceDict(recipe.Price, priceDict);
                foreach (InventoryStackDescription stackDesc in inputStacks)
                {
                    string id = stackDesc.Id;
                    if (priceDict.ContainsKey(id))
                    {
                        priceDict[id] = priceDict[id] - 1;
                        if (priceDict[id] <= 0)
                        {
                            priceDict.Remove(id);
                        }
                    }
                }
                if (priceDict.Count == 0)
                {
                    return recipeId;
                }
            }
            foreach (InventoryStackDescription stackDesc in inputStacks)
            {
                if (!stackDesc.Tags.Contains(cookingRules.CookableStackTag))
                {
                    return cookingRules.BadDefaultRecipe;
                }
            }
            return cookingRules.GoodDefaultRecipe;
        }

        // PORTED_RVA: 0x5e85ebc
        private List<InventoryStackDescription> FilterStacksByGrade(global::Client.Models.References.References references, List<InventoryStackDescription> inputStacks)
        {
            int minGrade = int.MaxValue;
            foreach (InventoryStackDescription stackDesc in inputStacks)
            {
                if (stackDesc is FishInventoryStackDescription fishDesc && fishDesc.Grade < minGrade)
                {
                    minGrade = fishDesc.Grade;
                }
            }
            for (int i = 0; i < inputStacks.Count; i++)
            {
                if (inputStacks[i] is FishInventoryStackDescription fishDesc && fishDesc.Grade > minGrade)
                {
                    inputStacks[i] = GetGradeFisfStack(references, fishDesc, minGrade);
                }
            }
            return inputStacks;
        }

        // PORTED_RVA: 0x5e864d4
        private InventoryStackDescription GetGradeFisfStack(global::Client.Models.References.References references, FishInventoryStackDescription fishStack, int fishGrade)
        {
            List<HashSet<string>> fishGroups = references.CookingRules.FishGroups;
            var inventoryStacks = references.InventoryStacks;
            foreach (HashSet<string> group in fishGroups)
            {
                if (!group.Contains(fishStack.Id))
                {
                    continue;
                }
                foreach (string stackId in group)
                {
                    FishInventoryStackDescription candidate = inventoryStacks.Get<FishInventoryStackDescription>(stackId);
                    if (candidate.Grade == fishGrade)
                    {
                        return candidate;
                    }
                }
            }
            return fishStack;
        }

        // PORTED_RVA: 0x5e8610c
        private void FillPriceDict(List<(string, IntPrivate)> recipePrice, Dictionary<string, int> priceDict)
        {
            foreach ((string itemId, IntPrivate amount) in recipePrice)
            {
                int value = amount.GetValue();
                priceDict[itemId] = priceDict.TryGetValue(itemId, out int current) ? current + value : value;
            }
        }

        // PORTED_RVA: 0x5e862f8
        protected override bool CheckRecipePrice(IWorkbenchRecipeDescription recipe)
        {
            return recipe.Price.All(price => _inputInventories.GetStackAmount(price.Item1) >= price.Item2.GetValue());
        }

        // PORTED_RVA: 0x5e86804
        private double GetCookingTime()
        {
            CookingRulesDescription cookingRules = Context.References.CookingRules;
            int defaultTime = cookingRules.DefaultStackCookingTime;
            double total = 0.0;
            foreach (var inventory in _inputInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        InventoryStackDescription desc = cell.Stack.GetDescription();
                        if (!cookingRules.CookingTime.TryGetValue(desc.Id, out int time))
                        {
                            time = defaultTime;
                        }
                        total += time;
                    }
                }
            }
            return total;
        }

        // PORTED_RVA: 0x5e86d98
        public bool CheckToStart()
        {
            if (Working)
            {
                return false;
            }
            string requiredTag = Context.References.CookingRules.RequiredTag;
            foreach (var inventory in _inputInventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty() && cell.Stack.GetDescription().Tags.Contains(requiredTag))
                    {
                        return true;
                    }
                }
            }
            return string.IsNullOrEmpty(requiredTag) && _outputInventories.IsEmpty();
        }

        // PORTED_RVA: 0x5e87390
        public bool CheckToStart(GameManager manager, KitchenWorkbenchRecipeDescription recipeDescription, IInventoriesGetter inventoriesGetter)
        {
            if (Working)
            {
                return false;
            }
            List<CommonInventoriesContext> inventories = inventoriesGetter.GetInventories(manager.Player).ToList();
            foreach ((string stackId, IntPrivate amount) in recipeDescription.Price)
            {
                if (!InventoriesHasEnoughStack(inventories, stackId, amount.GetValue()))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5e875d0
        private bool InventoriesHasEnoughStack(IEnumerable<CommonInventoriesContext> inventories, string stackId, int stackAmount)
        {
            int count = 0;
            foreach (CommonInventoriesContext inv in inventories)
            {
                count += inv.Inventories.GetStackAmount(stackId);
                if (count >= stackAmount)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5e87924
        public async IAwaiter<bool> StartCook(GameManager manager, KitchenWorkbenchRecipeDescription recipeDescription, IInventoriesGetter inventoriesGetter, string spiceStackId)
        {
            ClearKitchen();
            _lastRecipeId = recipeDescription.Id;
            _spiceStackId = spiceStackId;
            SetRecipe(recipeDescription);
            _cookingTime = _description.Recipes[recipeDescription.Id].Generate(manager.Player, manager.EntityContext.Arguments);
            _cookingEndTs = _tsNow.Now + _cookingTime;
            List<CommonInventoriesContext> inventories = inventoriesGetter.GetInventories(manager.Player).ToList();
            PayRecipePrice(recipeDescription, inventories);
            PaySpice(_spiceStackId, 1, inventories);
            await TryToStartWork(Recipe);
            return true;
        }

        // PORTED_RVA: 0x5e87a50
        private void PayRecipePrice(KitchenWorkbenchRecipeDescription recipeDescription, List<CommonInventoriesContext> inventoriesContexts)
        {
            int ingredientIndex = 0;
            foreach ((string stackId, IntPrivate amount) in recipeDescription.Price)
            {
                int remaining = amount.GetValue();
                for (int i = 0; i < remaining; i++)
                {
                    _lastIngredients[ingredientIndex++] = stackId;
                }
                foreach (CommonInventoriesContext inv in inventoriesContexts)
                {
                    int removeAmount = Math.Min(inv.Inventories.GetStackAmount(stackId), remaining);
                    inv.Inventories.RemoveStackAmount(stackId, removeAmount);
                    remaining = Math.Max(0, remaining - removeAmount);
                    if (remaining == 0)
                    {
                        break;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5e87e74
        private void PaySpice(string spiceStackId, int spiceAmount, List<CommonInventoriesContext> inventoriesContexts)
        {
            if (string.IsNullOrEmpty(spiceStackId))
            {
                return;
            }
            foreach (CommonInventoriesContext inv in inventoriesContexts)
            {
                int removeAmount = Math.Min(inv.Inventories.GetStackAmount(spiceStackId), spiceAmount);
                inv.Inventories.RemoveStackAmount(spiceStackId, removeAmount);
                spiceAmount = Math.Max(0, spiceAmount - removeAmount);
                if (spiceAmount == 0)
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5e8811c
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x5e881cc
        public bool CheckToStop()
        {
            return Working && _tsNow.Now >= _cookingEndTs;
        }

        // PORTED_RVA: 0x5e88298
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("cooking_end_ts", _cookingEndTs);
            writer.NextValue();
            writer.WriteKeyValue("cooking_time", _cookingTime);
            writer.NextValue();
            writer.WriteKeyValue("last_ingredients", _lastIngredients);
            writer.NextValue();
            writer.WriteKeyValue("last_paid_price", _lastPaidPrice);
            writer.NextValue();
            writer.WriteKeyValue("last_recipe", _lastRecipeId);
            writer.NextValue();
            writer.WriteKeyValue("spice_stack", _spiceStackId);
            writer.WriteDictionaryEnd();
        }
    }
}
