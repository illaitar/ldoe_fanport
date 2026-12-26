// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.MultiCatHouseWorkbench
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Models.Cats;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Builder.Workbench
{
    public sealed class MultiCatHouseWorkbench : Workbench<CatHouseWorkbenchDescription>, ICatHouseWorkbench
    {
        private readonly IDictionary<string, int> _items;
        private readonly CatsModel _catsModel;
        private readonly IDictionary<string, double> _pendingResources;
        private readonly Dictionary<int, AwardedReward> _foundRewards;
        private Dictionary<string, object> _cachedAnalyticsFields;
        private int _cachedExperience;

        public event Action PendingRewardsChanged;

        // PORTED_RVA: 0x5e8c4fc
        public override bool NeedConfirmBeforeRemove => Working || Points > 0;

        public int WorkbenchIndex { get; private set; } = -1;
        public int CatIndex { get; private set; }
        public int Points { get; private set; }
        public string CatCharacterId { get; private set; }

        // PORTED_RVA: 0x5e8c590
        public IDictionary<string, double> PendingResources => _pendingResources;

        // PORTED_RVA: 0x5e8c598
        public IReadOnlyDictionary<int, AwardedReward> FoundRewards => _foundRewards;

        // PORTED_RVA: 0x5e8c5a0
        public int FoundRewardsCount => _foundRewards.Count;

        // PORTED_RVA: 0x5e8c714
        public bool HasPendingReward => !_outputInventories.IsEmpty() || _pendingResources.Count > 0;

        // PORTED_RVA: 0x5e8c850
        public MultiCatHouseWorkbench(string guid, EntityContext context, CatHouseWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(guid, context, description, tsNow, initNode)
        {
            Points = initNode.GetInt("points");
            CatCharacterId = initNode.GetString("cat_character_id");
            CatIndex = initNode.GetInt("cat_index", -1);
            List<FishGroupInfoDescription> fishGroups = context.Player.CatsModel.GetFishGroups();
            _items = new Dictionary<string, int>();
            foreach (FishGroupInfoDescription fishGroup in fishGroups)
            {
                foreach ((string itemId, int value) in fishGroup.Items)
                {
                    if (!_items.ContainsKey(itemId))
                    {
                        _items.Add(itemId, value);
                    }
                }
            }
            _catsModel = context.Player.CatsModel;
            _pendingResources = initNode.GetDictionaryStringDouble("pending_resources");
            _foundRewards = new Dictionary<int, AwardedReward>();
            IDictionary<string, object> foundRewardsNode = initNode.TryGetNode("found_rewards");
            foreach ((string key, object value) in foundRewardsNode)
            {
                _foundRewards[int.Parse(key)] = new AwardedReward((IDictionary<string, object>)value);
            }
        }

        // PORTED_RVA: 0x5e79ae4
        public void AddPendingResource(string resourceId, double amount)
        {
            if (amount <= 0.0)
            {
                return;
            }
            _pendingResources[resourceId] = _pendingResources.TryGetValue(resourceId, out double existing) ? existing + amount : amount;
            PendingRewardsChanged?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5e8d318
        public void ClearPendingResources()
        {
            if (_pendingResources.Count == 0)
            {
                return;
            }
            _pendingResources.Clear();
            PendingRewardsChanged?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5e79ca8
        public void AddFoundReward(int rank, AwardedReward reward)
        {
            _foundRewards[rank] = reward;
            PendingRewardsChanged?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5e8d464
        public void SetFoundRewards(IReadOnlyDictionary<int, AwardedReward> foundRewards)
        {
            _foundRewards.Clear();
            foreach ((int rank, AwardedReward reward) in foundRewards)
            {
                _foundRewards[rank] = reward;
            }
        }

        // PORTED_RVA: 0x5e8d794
        public void ClearFoundRewards()
        {
            if (_foundRewards.Count == 0)
            {
                return;
            }
            _foundRewards.Clear();
            PendingRewardsChanged?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5e8d850
        public void CalculateStartPoints()
        {
            if (_inputInventories.IsEmpty())
            {
                return;
            }
            foreach (IInventoryStack stack in _inputInventories.Stacks)
            {
                AddStack(stack.Id, stack.GetAmount());
            }
            _inputInventories.ClearCells();
        }

        // PORTED_RVA: 0x5e8df10
        protected override void OnCreationInit()
        {
        }

        // PORTED_RVA: 0x5e8df14
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5e8df18
        public void SetCatCharacterId(string catCharacterId)
        {
            CatCharacterId = catCharacterId;
        }

        // PORTED_RVA: 0x5e8df20
        public void SetWorkbenchIndex(int workbenchIndex)
        {
            WorkbenchIndex = workbenchIndex;
        }

        // PORTED_RVA: 0x5e8df28
        public void SetCatIndex(int catIndex)
        {
            CatIndex = catIndex;
            CallChanged();
        }

        // PORTED_RVA: 0x5e8df80
        public bool TryGetCatStack(out ICatInventoryStack stack)
        {
            stack = null;
            if (CatIndex < 0)
            {
                return false;
            }
            stack = _catsModel.GetCat(CatIndex);
            return stack != null;
        }

        // PORTED_RVA: 0x5e8dfec
        public bool IsMaxPoints()
        {
            CatInventoryStack cat = _catsModel.GetCat(CatIndex);
            int maxSegment = Math.Clamp(cat.Rewards.Count, 1, _description.SegmentsValues.Length - 1);
            return Points >= _description.SegmentsValues[maxSegment];
        }

        // PORTED_RVA: 0x5e8e138
        public int GetMaxAmountToAdd(string stackId, int stackAmount)
        {
            if (!_items.TryGetValue(stackId, out int itemPoints))
            {
                return 0;
            }
            CatInventoryStack cat = _catsModel.GetCat(CatIndex);
            int maxSegment = Math.Clamp(cat.Rewards.Count, 1, _description.SegmentsValues.Length - 1);
            int remainingPoints = _description.SegmentsValues[maxSegment] - Points;
            if (remainingPoints <= 0)
            {
                return 0;
            }
            int count = itemPoints != 0 ? remainingPoints / itemPoints : 0;
            if (remainingPoints != count * itemPoints)
            {
                count++;
            }
            return Math.Clamp(count, 0, stackAmount);
        }

        // PORTED_RVA: 0x5e8dd50
        public void AddStack(string stackId, int stackAmount)
        {
            if (!_items.TryGetValue(stackId, out int itemPoints))
            {
                return;
            }
            if (stackAmount < 2)
            {
                stackAmount = 1;
            }
            int addedPoints = itemPoints * stackAmount;
            AddPoints(addedPoints);
            CatData catData = _catsModel.GetCat(CatIndex).Data;
            Dictionary<string, object> fields = Context.Player.CatsModel.GetAnalyticsAdditionalFields(catData);
            fields.Add("value_2", stackAmount);
            Context.AnalyticsManager.SendCatWorkbenchInput(stackId, catData.Experience, addedPoints, fields);
        }

        // PORTED_RVA: 0x5e8e3cc
        public void SetPoints(int points)
        {
            Points = points;
        }

        // PORTED_RVA: 0x5e8e3b8
        private void AddPoints(int addedPoints)
        {
            Points = Math.Max(0, Points + addedPoints);
        }

        // PORTED_RVA: 0x5e8e3d4
        private void CacheAnalyticsData()
        {
            CatData catData = _catsModel.GetCat(CatIndex).Data;
            _cachedExperience = catData.Experience;
            _cachedAnalyticsFields = Context.Player.CatsModel.GetAnalyticsAdditionalFields(catData);
            int segmentIndex = _description.GetSegmentIndex(Points) - 1;
            if (Points >= _description.SegmentsValues.Last())
            {
                segmentIndex = 5;
            }
            _cachedAnalyticsFields.Add("value_2", segmentIndex);
        }

        // PORTED_RVA: 0x5e8e51c
        public async IAwaiter<bool> StartWork()
        {
            if (!TryGetRecipe(out IWorkbenchRecipeDescription recipe))
            {
                return false;
            }
            IEither<IValue, IValue> result = await TryToStartWork(recipe);
            if (result.IsRight)
            {
                CatInventoryStack cat = _catsModel.GetCat(CatIndex);
                _catsModel.ChangeCatBusyStatus(cat, true);
                CacheAnalyticsData();
                Context.AnalyticsManager.SendCatWorkbenchStart(Points, _cachedExperience, _cachedAnalyticsFields);
            }
            return result.IsRight;
        }

        // PORTED_RVA: 0x5e8e5e4
        private bool TryGetRecipe(out IWorkbenchRecipeDescription recipe)
        {
            recipe = null;
            int segmentIndex = _description.GetSegmentIndex(Points);
            if (segmentIndex == 1)
            {
                return false;
            }
            string recipeId = _description.Recipes.First().Key;
            recipe = Context.References.WorkbenchRecipes[recipeId];
            return true;
        }

        // PORTED_RVA: 0x5e8e6d0
        protected override int CalculatePeriods(double recipeTime)
        {
            return 0;
        }

        // PORTED_RVA: 0x5e8e6d8
        protected override async IAwaiter<bool> InnerUpdate(IEntity player, double elapsedTime)
        {
            if (!Working)
            {
                return true;
            }
            if (_progress + elapsedTime < GetRecipeTime())
            {
                await MoveProgress(elapsedTime);
                return true;
            }
            return await Complete(player);
        }

        // PORTED_RVA: 0x5e8e7d0
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5e8e7d4
        private async IAwaiter<bool> Complete(IEntity player)
        {
            IWorkbenchRecipeDescription recipe = Recipe;
            await Clear();
            recipe?.AwardRecipe(this, player, player.Context.Arguments);
            SendResourceGetAnalytics("cat_workbench", recipe?.Id);
            if (_cachedAnalyticsFields == null)
            {
                CacheAnalyticsData();
            }
            CatInventoryStack cat = _catsModel.GetCat(CatIndex);
            _catsModel.ChangeCatBusyStatus(cat, false);
            int maxSegment = Math.Clamp(cat.Rewards.Count, 1, _description.SegmentsValues.Length - 1);
            int segmentIndex = Math.Min(_description.GetSegmentIndex(Points), maxSegment);
            int cost = _description.SegmentsValues[segmentIndex - 1];
            if (IsMaxPoints())
            {
                cost = _description.SegmentsValues[maxSegment];
            }
            Points = Math.Clamp(Points - cost, 0, _description.SegmentsValues.Last());
            CallChanged();
            return true;
        }

        // PORTED_RVA: 0x5e8e8bc
        protected override async IAwaiter<bool> InnerUpdateRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x5e8e96c
        public override async IAwaiter<bool> Skip()
        {
            IsSkipping = true;
            bool result = await Complete(Context.Player);
            IsSkipping = false;
            return result;
        }

        // PORTED_RVA: 0x5e8ea34
        protected override void SendTookAnalytics(string category, string takeAction, string workbenchId, string stackId, int amount)
        {
            if (_cachedAnalyticsFields == null)
            {
                CacheAnalyticsData();
            }
            Context.AnalyticsManager.SendCatWorkbenchTake(stackId, amount, _cachedExperience, _cachedAnalyticsFields);
        }

        // PORTED_RVA: 0x5e8ea8c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeWorkbench(writer);
            writer.NextValue();
            writer.WriteKeyValue("points", Points);
            writer.NextValue();
            writer.WriteKeyValue("cat_character_id", CatCharacterId);
            writer.NextValue();
            writer.WriteKeyValue("cat_index", CatIndex);
            if (_pendingResources.Count > 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("pending_resources", _pendingResources);
            }
            if (_foundRewards.Count > 0)
            {
                writer.NextValue();
                SerializationUtils.WriteCustomKeyValue(writer, "found_rewards", _foundRewards);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
