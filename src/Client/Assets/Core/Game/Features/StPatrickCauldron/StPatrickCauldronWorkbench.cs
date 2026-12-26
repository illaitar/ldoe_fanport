// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronWorkbench
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public sealed class StPatrickCauldronWorkbench : Workbench<StPatrickCauldronWorkbenchDescription>
    {
        private readonly IDictionary<string, int> _items;
        private double _endTs;

        // PORTED_RVA: 0x485ab18
        public override bool NeedConfirmBeforeRemove => Working || Points > 0;

        // PORTED_RVA: 0x485ab6c
        // PORTED_RVA: 0x485ab74
        public int Points { get; private set; }

        // PORTED_RVA: 0x485ab7c
        // PORTED_RVA: 0x485ab84
        public int RewardLevel { get; private set; }

        // PORTED_RVA: 0x485b488
        public int RequiredPoints => _description.RequiredPoints;

        // PORTED_RVA: 0x485b4a0
        public int MaxPoints => _description.MaxPoints;

        // PORTED_RVA: 0x485ab8c
        public StPatrickCauldronWorkbench(string guid, EntityContext context, StPatrickCauldronWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            Points = initNode.GetInt("points", 0);
            RewardLevel = initNode.GetInt("reward_level", 0);
            _endTs = initNode.GetDouble("end_ts", 0d);
            _items = _description.GetItems(context.References);
            Points = Math.Clamp(Points, 0, _description.MaxPoints);
            RewardLevel = Math.Clamp(RewardLevel, 0, _description.MaxRewardLevel);
        }

        // PORTED_RVA: 0x485b47c
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x485b480
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x485b484
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x485b4b4
        public bool IsMaxPoints()
        {
            return Points >= _description.MaxPoints;
        }

        // PORTED_RVA: 0x485b4e0
        public bool IsReadyToStart()
        {
            return Points >= _description.RequiredPoints;
        }

        // PORTED_RVA: 0x485b504
        public int GetMaxAmountToAdd(string stackId, int stackAmount)
        {
            if (!_items.TryGetValue(stackId, out int itemPoints))
            {
                return 0;
            }

            int diff = _description.RequiredPoints - Points;
            if (diff < 0)
            {
                return 0;
            }

            int count = itemPoints != 0 ? diff / itemPoints : 0;
            if (diff != count * itemPoints)
            {
                count++;
            }

            return Math.Clamp(count, 0, stackAmount);
        }

        // PORTED_RVA: 0x485b694
        public void AddStack(string stackId, int stackAmount)
        {
            if (!_items.TryGetValue(stackId, out int itemPoints))
            {
                return;
            }

            int clampedAmount = Math.Max(1, stackAmount);
            int addedPoints = itemPoints * clampedAmount;
            AddPoints(addedPoints);
            Context.AnalyticsManager.SendCauldronInput(stackId, clampedAmount, addedPoints);
        }

        // PORTED_RVA: 0x485b79c
        private void AddPoints(int addedPoints)
        {
            Points = Math.Clamp(Points + addedPoints, 0, _description.MaxPoints);
            CallChanged();
        }

        // PORTED_RVA: 0x485b81c
        public bool IsCanGradeLevel()
        {
            return _description.CanUpgradeLevel(RewardLevel);
        }

        // PORTED_RVA: 0x485b880
        public bool CanUpgradeRewardLevel()
        {
            return IsCanGradeLevel() && CanUpgradeRewardByRequiredItems();
        }

        // PORTED_RVA: 0x485b8a8
        public bool CanUpgradeRewardByRequiredItems()
        {
            int requiredCost = _description.RewardLevels[RewardLevel].UpgradeCost;
            CharacterModel character = Context.Player.Get<CharacterModel>("character");
            return character.Inventories.GetStackAmount(_description.RecipeLevelUpItemId) >= requiredCost;
        }

        // PORTED_RVA: 0x485b9dc
        public int NextUpgradeCost()
        {
            return _description.GetUpgradeCostToNextLevel(RewardLevel);
        }

        // PORTED_RVA: 0x485ba40
        public bool TryUpgradeRewardLevelLocal()
        {
            if (!IsCanGradeLevel() || !CanUpgradeRewardByRequiredItems())
            {
                return false;
            }

            int upgradeCost = _description.RewardLevels[RewardLevel].UpgradeCost;
            CharacterModel character = Context.Player.Get<CharacterModel>("character");
            character.Inventories.RemoveStackAmount(_description.RecipeLevelUpItemId, upgradeCost);
            RewardLevel = Math.Clamp(RewardLevel + 1, 0, _description.MaxRewardLevel);
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x485bbe4
        public async IAwaiter<bool> StartWork()
        {
            if (Points < _description.RequiredPoints)
            {
                return false;
            }

            string recipeId = _description.GetRecipeIdForLevel(RewardLevel);
            if (string.IsNullOrEmpty(recipeId))
            {
                return false;
            }

            IWorkbenchRecipeDescription recipe = Context.References.WorkbenchRecipes[recipeId];
            double duration = _description.Recipes[recipe.Id].Generate(Context.Player, Context.Arguments);
            _endTs = duration + _tsNow.Now;
            IEither<IValue, IValue> result = await TryToStartWork(recipe);
            if (result.IsRight)
            {
                Context.AnalyticsManager.SendCauldronStart(RewardLevel);
            }

            return result.IsRight;
        }

        // PORTED_RVA: 0x485bcac
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (!Working)
            {
                return true;
            }

            if (_tsNow.Now <= _endTs)
            {
                await MoveProgress(elapsedTime);
                return true;
            }

            await MoveProgress(0d);
            return await Complete(player);
        }

        // PORTED_RVA: 0x485bda4
        private async IAwaiter<bool> Complete(IEntity player)
        {
            IWorkbenchRecipeDescription recipe = Recipe;
            Points = Math.Clamp(Points - _description.RequiredPoints, 0, _description.RequiredPoints);
            await Clear();
            if (recipe != null)
            {
                recipe.AwardRecipe(this, player, player.Context.Arguments);
            }

            RewardLevel = 0;
            _endTs = 0d;
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x485be8c
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x485bf3c
        public override async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            bool result = await Complete(Context.Player);
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x485c004
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("points", Points);
            writer.NextValue();
            writer.WriteKeyValue("reward_level", RewardLevel);
            writer.NextValue();
            writer.WriteKeyValue("end_ts", _endTs);
            writer.WriteDictionaryEnd();
        }
    }
}
