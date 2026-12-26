// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.RepairWorkbench
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Builder.Workbench
{
    public class RepairWorkbench : Workbench<RepairWorkbenchDescription>
    {
        public class RepairData
        {
            // PORTED_RVA: 0x5ea228c
            // PORTED_RVA: 0x5ea2294
            public int StartDurabilityPercents { get; set; }

            // PORTED_RVA: 0x5ea229c
            // PORTED_RVA: 0x5ea22a4
            public int FinalDurabilityPercents { get; set; }

            // PORTED_RVA: 0x5ea22ac
            // PORTED_RVA: 0x5ea22b4
            public double RepairingTime { get; set; }

            // PORTED_RVA: 0x5ea22bc
            // PORTED_RVA: 0x5ea22c4
            public double RepairEndTs { get; set; }

            // PORTED_RVA: 0x5ea22cc
            public override string ToString()
            {
                return string.Format(
                    "StartDurabilityPercents: {0}, FinalDurabilityPercents: {1}, RepairingTime: {2}, RepairEndTs: {3}",
                    StartDurabilityPercents,
                    FinalDurabilityPercents,
                    RepairingTime,
                    RepairEndTs);
            }

            // PORTED_RVA: 0x5e9edb8
            public RepairData()
            {
            }
        }

        private RepairWithSparePartsWorkbenchRecipeDescription _repairRecipe;
        private RepairData _repairData;
        private bool _repairedItemIsTaken;

        // PORTED_RVA: 0x5e9e93c
        // PORTED_RVA: 0x5e9e9e4
        public event Action UpdateRecipe;

        // PORTED_RVA: 0x5e9ea90
        public RepairWithSparePartsWorkbenchRecipeDescription RepairRecipe => _repairRecipe;

        // PORTED_RVA: 0x5e9ea98
        private IInventoryCell _rewardCell => OutputInventories.InventoryParts[0].Cells[0];

        // PORTED_RVA: 0x5e9ec00
        public RepairWorkbench(
            string guid,
            EntityContext context,
            RepairWorkbenchDescription description,
            ITsNow tsNow,
            IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            _repairRecipe = Recipe as RepairWithSparePartsWorkbenchRecipeDescription;
            _repairedItemIsTaken = initNode.GetBool("repaired_item_is_taken", true);
            FillRepairData(initNode);
        }

        // PORTED_RVA: 0x5e9edc0
        private void FillRepairData(IDictionary<string, object> initNode)
        {
            _repairData = new RepairData();
            _repairData.RepairingTime = initNode.GetDouble("repairing_time");
            _repairData.RepairEndTs = initNode.GetDouble("repair_end_ts");
            if (OutputInventories.InventoryParts.Count < 1 || _rewardCell.IsEmpty())
            {
                return;
            }

            IDurabilityInventoryStack durabilityStack = _rewardCell.Stack as IDurabilityInventoryStack;
            if (_repairRecipe == null)
            {
                _repairData.StartDurabilityPercents = durabilityStack.Durability;
                _repairData.FinalDurabilityPercents = durabilityStack.Durability;
            }
            else
            {
                _repairData.StartDurabilityPercents = CalcStartDurabilityPercents(durabilityStack);
                _repairData.FinalDurabilityPercents = CalcFinalDurabilityPercents(durabilityStack);
            }
        }

        // PORTED_RVA: 0x5e9f36c
        protected override void OnAttach()
        {
            InventoriesChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x5e9f404
        protected override void OnDetach()
        {
            InventoriesChanged -= OnInventoriesChanged;
        }

        // PORTED_RVA: 0x5e9f49c
        public bool CheckStartRepair()
        {
            return _repairRecipe != null
                && !_rewardCell.IsEmpty()
                && _repairRecipe.CalcDurabilityPercentsInSpareParts(
                    Context.Player,
                    this,
                    _rewardCell.Stack as IDurabilityInventoryStack) > 0;
        }

        // PORTED_RVA: 0x5e9f64c
        public async IAwaiter<bool> StartRepair()
        {
            if (!CheckStartRepair())
            {
                return false;
            }

            _repairData.RepairEndTs = _tsNow.Now + _repairData.RepairingTime;
            var res = await TryToStartWork(_repairRecipe);
            if (res.IsRight)
            {
                _repairedItemIsTaken = false;
                SendStartRepairAnalytics();
            }

            return true;
        }

        // PORTED_RVA: 0x5e9f714
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (Working && _tsNow.Now >= _repairData.RepairEndTs)
            {
                return await Complete();
            }

            return true;
        }

        // PORTED_RVA: 0x5e9f7dc
        private async IAwaiter<bool> Complete()
        {
            IWorkbenchRecipeDescription recipe = _repairRecipe;
            await Clear();
            AwardRecipe(recipe);
            UpdateCurrentRecipe();
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x5e9f8a8
        protected override double GetSkipPriceAmount()
        {
            return (int)Recipe.SkipTimer.Generate(Math.Max(_repairData.RepairEndTs - _tsNow.Now, 0.0));
        }

        // PORTED_RVA: 0x5e9fabc
        public override async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            bool result = await Complete();
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x5e9fb84
        public int GetRepairPercentsByStack(IInventoryStack stack)
        {
            return _repairRecipe.GetRepairPercentsByStack(Context.Player, stack);
        }

        // PORTED_RVA: 0x5e9fbc8
        private void OnInventoriesChanged(IWorkbench workbench)
        {
            UpdateCurrentRecipe();
        }

        // PORTED_RVA: 0x5e9fbcc
        private void UpdateCurrentRecipe()
        {
            _repairRecipe = GetRecipe();
            SetRecipe(_repairRecipe);
            if (_rewardCell.Stack != null && _rewardCell.Stack is IDurabilityInventoryStack durabilityStack)
            {
                if (_repairRecipe == null)
                {
                    _repairData.RepairingTime = 0.0;
                    _repairData.StartDurabilityPercents = durabilityStack.Durability;
                    _repairData.FinalDurabilityPercents = durabilityStack.Durability;
                }
                else
                {
                    _repairData.RepairingTime = CheckStartRepair() ? CalcRepairTime(_repairRecipe) : 0.0;
                    _repairData.StartDurabilityPercents = CalcStartDurabilityPercents(durabilityStack);
                    _repairData.FinalDurabilityPercents = CalcFinalDurabilityPercents(durabilityStack);
                }
            }
            else
            {
                _repairData.StartDurabilityPercents = 0;
                _repairData.FinalDurabilityPercents = 0;
                _repairData.RepairingTime = 0.0;
            }

            UpdateRecipe?.Invoke();
        }

        // PORTED_RVA: 0x5ea03cc
        public int CalcItemsCountForFullRepairing(IInventoryStack stack)
        {
            IDurabilityInventoryStack durabilityStack = (IDurabilityInventoryStack)_rewardCell.Stack;
            int durability = durabilityStack.Durability;
            int maxDurability = durabilityStack.GetMaximumDurability();
            int startPercent = maxDurability != 0 ? (durability * 100) / maxDurability : 0;
            int sparePercents = _repairRecipe.CalcDurabilityPercentsInSpareParts(Context.Player, this, durabilityStack);
            int neededPercents = 100 - sparePercents - startPercent;
            int perItemPercents = GetRepairPercentsByStack(stack);
            if (neededPercents <= 0 || perItemPercents == 0)
            {
                return 0;
            }

            return (int)((float)neededPercents / perItemPercents);
        }

        // PORTED_RVA: 0x5ea065c
        public bool CheckCanItemBeRepaired(string stackId)
        {
            foreach (string recipeId in _description.Recipes.Keys)
            {
                if (Context.References.WorkbenchRecipes[recipeId] is RepairWithSparePartsWorkbenchRecipeDescription recipe
                    && recipe.SpareParts[0].Item1 == stackId)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5ea0a7c
        public RepairWithSparePartsWorkbenchRecipeDescription GetRecipeForItem(string itemId)
        {
            if (_rewardCell.IsEmpty())
            {
                return null;
            }

            foreach (string recipeId in _description.Recipes.Keys)
            {
                if (Context.References.WorkbenchRecipes[recipeId] is RepairWithSparePartsWorkbenchRecipeDescription recipe
                    && recipe.SpareParts[0].Item1 == itemId)
                {
                    return recipe;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ea0060
        private double CalcRepairTime(RepairWithSparePartsWorkbenchRecipeDescription recipe)
        {
            int percents = recipe.CalcDurabilityPercentsInSpareParts(
                Context.Player,
                this,
                (IDurabilityInventoryStack)_rewardCell.Stack);
            double onePercentTime = _description.TimeToRepairOnePercentDurability.Generate(Context.Player, Context.Arguments);
            double minRepairTime = _description.MinRepairTime.Generate(Context.Player, Context.Arguments);
            double baseTime = Math.Max(onePercentTime * percents, minRepairTime);
            double modifier = _description.RecipesTimeModifier.Generate(Context.Player, Context.Arguments);
            return baseTime * modifier;
        }

        // PORTED_RVA: 0x5e9f2f8
        private int CalcFinalDurabilityPercents(IDurabilityInventoryStack stackForRepair)
        {
            int start = CalcStartDurabilityPercents(stackForRepair);
            int added = _repairRecipe.CalcDurabilityPercentsInSpareParts(Context.Player, this, stackForRepair);
            int total = start + added;
            if (total > 100)
            {
                total = 100;
            }

            return total < 0 ? 0 : total;
        }

        // PORTED_RVA: 0x5e9f140
        private int CalcStartDurabilityPercents(IDurabilityInventoryStack stackForRepair)
        {
            int durability = stackForRepair.Durability;
            int maxDurability = stackForRepair.GetMaximumDurability();
            double rounded = Math.Round((double)((durability * 100f) / maxDurability), 0, MidpointRounding.AwayFromZero);
            int result = (int)rounded;
            if (result > 100)
            {
                result = 100;
            }

            if (double.IsInfinity(rounded))
            {
                return 0;
            }

            return result < 0 ? 0 : result;
        }

        // PORTED_RVA: 0x5ea0f28
        public float GetRepairingProgress()
        {
            if (!Working)
            {
                return 0f;
            }

            float ratio = (float)((_repairData.RepairEndTs - _tsNow.Now) / _repairData.RepairingTime);
            if (ratio < 0f)
            {
                return 1f;
            }

            return 1f - Math.Min(ratio, 1f);
        }

        // PORTED_RVA: 0x5ea102c
        public RepairData GetRepairData()
        {
            return _repairData;
        }

        // PORTED_RVA: 0x5e9feb4
        private RepairWithSparePartsWorkbenchRecipeDescription GetRecipe()
        {
            if (_rewardCell.IsEmpty())
            {
                return null;
            }

            string id = _rewardCell.Stack.Id;
            if (_rewardCell.IsEmpty())
            {
                return null;
            }

            foreach (string recipeId in _description.Recipes.Keys)
            {
                if (Context.References.WorkbenchRecipes[recipeId] is RepairWithSparePartsWorkbenchRecipeDescription recipe
                    && recipe.SpareParts[0].Item1 == id)
                {
                    return recipe;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5ea1034
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5ea1038
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x5ea10e8
        protected override bool CheckSendTookAnalytics(string stackId, int prevAmount, int newAmount)
        {
            if (_repairedItemIsTaken)
            {
                return false;
            }

            return newAmount < prevAmount && _description.SendTookAnalytics;
        }

        // PORTED_RVA: 0x5ea116c
        protected override void OnSendTookAnalytics()
        {
            _repairedItemIsTaken = true;
        }

        // PORTED_RVA: 0x5ea1178
        private void SendStartRepairAnalytics()
        {
            int modCount = _rewardCell.Stack is WeaponInventoryStack weaponStack ? weaponStack.ModifiedSlotsCount : 0;
            int diff = _repairData.FinalDurabilityPercents - _repairData.StartDurabilityPercents;
            Dictionary<string, object> dict = new Dictionary<string, object>();
            List<IInventoryCell> cells = InputInventories.InventoryParts[0].Cells;
            if (cells.Count >= 0)
            {
                dict.Add("sublabel_1", !cells[0].IsEmpty() ? cells[0].Stack.Id : string.Empty);
                dict.Add("value_1", cells[0].Stack is WeaponInventoryStack ws ? ws.ModifiedSlotsCount : 0);
                if (cells.Count > 0)
                {
                    dict.Add("sublabel_2", !cells[1].IsEmpty() ? cells[1].Stack.Id : string.Empty);
                    dict.Add("value_2", !cells[1].IsEmpty() ? cells[1].Stack.GetAmount() : 0);
                    if (cells.Count > 1)
                    {
                        dict.Add("sublabel_3", !cells[2].IsEmpty() ? cells[2].Stack.Id : string.Empty);
                        dict.Add("value_3", !cells[2].IsEmpty() ? cells[2].Stack.GetAmount() : 0);
                    }
                }
            }

            IInventoryStack rewardStack = _rewardCell.Stack;
            string rewardId = rewardStack != null ? rewardStack.Id : null;
            Context.AnalyticsManager.CustomTrack(
                true,
                true,
                "workbench_repair",
                "start",
                rewardId,
                modCount,
                diff.ToString(),
                dict);
        }

        // PORTED_RVA: 0x5ea1eb0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("repair_end_ts", _repairData.RepairEndTs);
            writer.NextValue();
            writer.WriteKeyValue("repairing_time", _repairData.RepairingTime);
            writer.NextValue();
            writer.WriteKeyValue("repaired_item_is_taken", _repairedItemIsTaken);
            writer.WriteDictionaryEnd();
        }
    }
}
