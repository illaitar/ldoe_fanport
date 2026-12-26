// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmWorkbench
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using UnityEngine;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public class AnimalFarmWorkbench : Workbench<AnimalFarmWorkbenchDescription>
    {
        // PORTED_RVA: 0x486d148
        // PORTED_RVA: 0x486d1e4
        public event EventHandler OnSpawnComplete;

        // PORTED_RVA: 0x486d280
        public override bool NeedConfirmBeforeRemove => Working || Ready;

        // PORTED_RVA: 0x486d2d4
        // PORTED_RVA: 0x486d2dc
        public bool Ready { get; private set; }

        // PORTED_RVA: 0x486d2e4
        // PORTED_RVA: 0x486d2ec
        public double EndTs { get; private set; }

        // PORTED_RVA: 0x486cdec
        public int RequiredSeeds => _description.RequiredSeeds;

        // PORTED_RVA: 0x486d2f4
        public int SpawnLimit => _description.SpawnLimit;

        // PORTED_RVA: 0x486d33c
        public string SpawnRecipeId => _description.SpawnRecipeId;

        // PORTED_RVA: 0x486d384
        public string SpawnRewardStackId { get; }

        // PORTED_RVA: 0x4869e9c
        public AnimalFarmWorkbench(string guid, EntityContext context, AnimalFarmWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            Ready = initNode.GetBool("ready", false);
            EndTs = initNode.GetDouble("end_ts", 0d);
            SpawnRewardStackId = TryGetSpawnRecipeRewardStack(out IInventoryStack rewardStack) ? rewardStack.Id : string.Empty;
        }

        // PORTED_RVA: 0x486d45c
        protected override void OnCreationInit()
        {
            SetupOutputPreviewCell(true);
        }

        // PORTED_RVA: 0x486d600
        protected override void OnAttach()
        {
            SetupOutputPreviewCell(true);
        }

        // PORTED_RVA: 0x486d608
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x486d60c
        public bool CanFeed()
        {
            return !Working && !Ready;
        }

        // PORTED_RVA: 0x4869d08
        public bool CanSpawn()
        {
            return !Working && Ready;
        }

        // PORTED_RVA: 0x486d660
        public bool IsCorrectFeedStack(string stackId)
        {
            if (string.IsNullOrEmpty(stackId))
            {
                return false;
            }

            return stackId == _description.FeedItemId;
        }

        // PORTED_RVA: 0x486d6d4
        public bool HasEnoughReservedResource(string stackId, int stackAmount)
        {
            return IsCorrectFeedStack(stackId) && stackAmount >= _description.RequiredSeeds;
        }

        // PORTED_RVA: 0x486d74c
        public int GetMaxAmountToAdd(IInventoryStack stack, int stackAmount)
        {
            if (!IsCorrectFeedStack(stack.Id))
            {
                return 0;
            }

            int maxAmount = _inputInventories.GetStackMaxAmountInCell(stack);
            IInventoryCell cell = _inputInventories.InventoryParts[0].Cells.First();
            int currentAmount = cell.IsEmpty() ? 0 : cell.Stack.GetAmount();
            int free = Math.Max(0, maxAmount - currentAmount);
            return Math.Min(free, stackAmount);
        }

        // PORTED_RVA: 0x486db58
        public int GetSpawnedAliveCount()
        {
            return AnimalFarmCreatureCounter.CountByAvatarIds(Context.Location, _description.SpawnAvatarIds).Alive;
        }

        // PORTED_RVA: 0x486dbb4
        public int GetSpawnedDeadCount()
        {
            return AnimalFarmCreatureCounter.CountByAvatarIds(Context.Location, _description.SpawnAvatarIds).Dead;
        }

        // PORTED_RVA: 0x486dc14
        public int GetSpawnedCount()
        {
            return AnimalFarmCreatureCounter.CountByAvatarIds(Context.Location, _description.SpawnAvatarIds).Total;
        }

        // PORTED_RVA: 0x486dc78
        public bool IsSpawnLimitReached()
        {
            return GetSpawnedCount() >= SpawnLimit;
        }

        // PORTED_RVA: 0x486dca8
        public async IAwaiter<bool> Feed(string stackId, int stackAmount)
        {
            if (Working || Ready || GetSpawnedCount() >= SpawnLimit || !HasEnoughReservedResource(stackId, stackAmount))
            {
                return false;
            }

            string recipeId = _description.CooldownRecipeId;
            if (string.IsNullOrEmpty(recipeId) || !Context.References.WorkbenchRecipes.ContainsKey(recipeId))
            {
                return false;
            }

            IWorkbenchRecipeDescription recipe = Context.References.WorkbenchRecipes[recipeId];
            double duration = _description.Recipes[recipe.Id].Generate(Context.Player, Context.Arguments);
            Ready = false;
            EndTs = duration + _tsNow.Now;

            IEither<IValue, IValue> result = await TryToStartWork(recipe);
            if (result.IsRight)
            {
                CallChanged();
                return true;
            }

            EndTs = 0d;
            Ready = true;
            return false;
        }

        // PORTED_RVA: 0x486dd98
        public async IAwaiter<bool> ResetGrowth()
        {
            if (!Working && !Ready)
            {
                return false;
            }

            await Clear();
            EndTs = 0d;
            Ready = false;
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x486de60
        public bool TrySpawnByRecipe(Transform spawnTransform)
        {
            if (Working || !Ready || spawnTransform == null)
            {
                return false;
            }

            if (GetSpawnedCount() >= SpawnLimit)
            {
                return false;
            }

            string recipeId = _description.SpawnRecipeId;
            if (string.IsNullOrEmpty(recipeId) || !Context.References.WorkbenchRecipes.ContainsKey(recipeId))
            {
                return false;
            }

            if (!TryConsumeReady())
            {
                return false;
            }

            IWorkbenchRecipeDescription recipe = Context.References.WorkbenchRecipes[recipeId];
            Arguments arguments = Arguments.GetFromPoolAndPrepare(Context.Arguments);
            try
            {
                arguments.Set("location", Context.Location);
                arguments.Set("character", Context.Player.Character);
                FillSpawnArguments(arguments, spawnTransform);
                recipe.AwardRecipe(this, Context.Player, arguments);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("[AnimalFarmWorkbench:TrySpawnByRecipe] " + ex.Message);
                RestoreReadyAfterFailedSpawn();
                return false;
            }
            finally
            {
                arguments.Release();
            }
        }

        // PORTED_RVA: 0x486e358
        protected virtual void FillSpawnArguments(Arguments arguments, Transform spawnTransform)
        {
            Vector3 position = spawnTransform.position;
            arguments.AddDouble("x", position.x);
            arguments.AddDouble("y", position.y);
            arguments.AddDouble("z", position.z);
            arguments.Set("rotation", (double)spawnTransform.eulerAngles.y);
        }

        // PORTED_RVA: 0x4869e20
        public void RestoreReadyAfterFailedSpawn()
        {
            if (!Working && !Ready)
            {
                Ready = true;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x4869d5c
        public bool TryConsumeReady()
        {
            if (!Working && Ready)
            {
                Ready = false;
                CallChanged();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x486e468
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (!Working)
            {
                return true;
            }

            if (_tsNow.Now <= EndTs)
            {
                await MoveProgress(elapsedTime);
                return true;
            }

            await MoveProgress(0d);
            return await Complete();
        }

        // PORTED_RVA: 0x486e544
        private async IAwaiter<bool> Complete()
        {
            await Clear();
            EndTs = 0d;
            Ready = true;
            CallChanged();
            OnSpawnComplete?.Invoke(this, EventArgs.Empty);
            return true;
        }

        // PORTED_RVA: 0x486e60c
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x486e6bc
        public override bool IsEmpty()
        {
            if (_inputInventories.OccupiedCellsCount() != 0)
            {
                return false;
            }

            int outputCount = _outputInventories.OccupiedCellsCount();
            if (outputCount == 0)
            {
                return true;
            }

            if (outputCount == 1)
            {
                return IsPreviewOutputOnly();
            }

            return false;
        }

        // PORTED_RVA: 0x486e9f0
        public override async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            bool result = await Complete();
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x486eab8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("ready", Ready);
            writer.NextValue();
            writer.WriteKeyValue("end_ts", EndTs);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x486d464
        private void SetupOutputPreviewCell(bool addStackIfEmpty)
        {
            IInventoryCell cell = GetFirstOutputCell();
            cell.SetRemovable(false);
            if (addStackIfEmpty && cell.IsEmpty() && TryGetSpawnRecipeRewardStack(out IInventoryStack rewardStack))
            {
                cell.Add(rewardStack);
            }
        }

        // PORTED_RVA: 0x486edb0
        private IInventoryCell GetFirstOutputCell()
        {
            if (_outputInventories?.InventoryParts == null || _outputInventories.InventoryParts.Count == 0)
            {
                return null;
            }

            IInventory inventory = _outputInventories.InventoryParts[0];
            if (inventory.Cells == null || inventory.Cells.Count == 0)
            {
                return null;
            }

            return inventory.Cells[0];
        }

        // PORTED_RVA: 0x486e7f4
        private bool IsPreviewOutputOnly()
        {
            IInventoryCell cell = GetFirstOutputCell();
            if (cell == null || cell.IsEmpty() || cell.IsRemovable())
            {
                return false;
            }

            if (!TryGetSpawnRecipeRewardStack(out IInventoryStack rewardStack))
            {
                return false;
            }

            IInventoryStack stack = cell.Stack;
            return stack != null && stack.Id == rewardStack.Id;
        }

        // PORTED_RVA: 0x486f0dc
        private bool TryGetSpawnRecipeRewardStack(out IInventoryStack rewardStack)
        {
            rewardStack = null;
            if (string.IsNullOrEmpty(_description.SpawnRecipeId))
            {
                return false;
            }

            if (!Context.References.WorkbenchRecipes.TryGetValue(_description.SpawnRecipeId, out IWorkbenchRecipeDescription recipe))
            {
                return false;
            }

            IEither<global::Models.Unit.Unit, IInventoryStack> either = recipe.GetRecipeRewardStack(Context.References);
            if (either.IsLeft || either.AsRight == null || either.AsRight.IsEmpty())
            {
                return false;
            }

            rewardStack = either.AsRight;
            return true;
        }
    }
}
