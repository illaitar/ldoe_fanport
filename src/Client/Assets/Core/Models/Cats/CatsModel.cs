// PORTED_CLASS: Assets.Core.Models.Cats.CatsModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Client.Helpers;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.Cats
{
    public class CatsModel : BaseCoreController, IModel, ISerializableObject
    {
        private const string CatsAtHomeInventory = "cats_at_home";
        private const string CatStackId = "adult_cat_stack";
        private const string KittenStackId = "kitten_stack";
        private const string CatPlaygroundBuildingId = "furniture_cat_playground";

        private readonly Player _player;
        private readonly CatsDescription _description;
        private readonly IInventories _catInventory;

        // PORTED_RVA: 0x5e681c0, 0x5e68270
        public event Action<(int catIndex, CatInventoryStackBase stack)> CatAdded;

        // PORTED_RVA: 0x5e68320, 0x5e683d0
        public event Action<CatInventoryStackBase> CatRemoved;

        // PORTED_RVA: 0x5e68480, 0x5e68530
        public event Action<(int catIndex, CatInventoryStackBase stack)> CatGrownUp;

        // PORTED_RVA: 0x5e685e0, 0x5e68690
        public event Action<CatInventoryStackBase> CatSkippedTimer;

        // PORTED_RVA: 0x5e68740, 0x5e687f0
        public event Action<CatInventoryStackBase> CatChanged;

        // PORTED_RVA: 0x5e688a0, 0x5e68950
        public event Action<CatInventoryStackBase> KittenFed;

        // PORTED_RVA: 0x5e68a00, 0x5e68ab0
        public event Action<CatInventoryStackBase> CatReleased;

        // PORTED_RVA: 0x5e68b60
        public bool IsSerializable => false;

        // PORTED_RVA: 0x5e69598
        public CatsModel(Player player)
        {
            _player = player;
            _description = _player.References.CatsDescription;
            _catInventory = _player.PlayerInventories.Get(CatsAtHomeInventory);
        }

        // PORTED_RVA: 0x5e6964c
        protected override void OnActivate()
        {
            _catInventory.StackAdded += OnStackAdded;
            _catInventory.StackRemoved += OnStackRemoved;
        }

        // PORTED_RVA: 0x5e697e0
        protected override void OnDeactivate()
        {
            _catInventory.StackAdded -= OnStackAdded;
            _catInventory.StackRemoved -= OnStackRemoved;
        }

        // PORTED_RVA: 0x5e69974
        private void OnStackAdded(IInventoryCell inventoryCell, IInventoryStack stack)
        {
            int catIndex = GetCatIndexByInventoriesAddInfo(_catInventory, inventoryCell);
            CatAdded?.Invoke((catIndex, (CatInventoryStackBase)stack));
        }

        // PORTED_RVA: 0x5e69a5c
        private int GetCatIndexByInventoriesAddInfo(IInventories inventory, IInventoryCell inventoryCell)
        {
            int totalCells = 0;
            int catIndex = -1;
            for (int i = 0; i < inventory.InventoryParts.Count; i++)
            {
                if (i < inventoryCell.InventoryIndex)
                {
                    totalCells += inventory.InventoryParts[i].Cells.Count;
                }
                else
                {
                    catIndex = totalCells + inventoryCell.CellIndex;
                }
            }
            return catIndex;
        }

        // PORTED_RVA: 0x5e69d48
        private void OnStackRemoved(IInventoryCell inventoryCell, IInventoryStack stack)
        {
            CatRemoved?.Invoke((CatInventoryStackBase)stack);
        }

        // PORTED_RVA: 0x5e68b68
        public bool HaveCats()
        {
            return !_catInventory.IsEmpty();
        }

        // PORTED_RVA: 0x5e68c18
        public int GetCatsSlotCount()
        {
            return _catInventory.Cells.Count();
        }

        // PORTED_RVA: 0x5e68cd8
        public int GetOccupiedCatsSlotCount()
        {
            return _catInventory.OccupiedCellsCount();
        }

        // PORTED_RVA: 0x5e68d7c
        public int GetAvailableCatsCount()
        {
            return GetCats().Count(catInfo => !((CatInventoryStack)catInfo.catStack).Busy);
        }

        // PORTED_RVA: 0x5e68e88
        public IEnumerable<(int catIndex, CatInventoryStackBase catStack)> GetCats()
        {
            int inventoryCellsCounter = 0;
            foreach (IInventory inventoryPart in _catInventory.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        yield return (inventoryCellsCounter + cell.CellIndex, cell.Stack as CatInventoryStackBase);
                    }
                }
                inventoryCellsCounter += inventoryPart.Cells.Count;
            }
        }

        // PORTED_RVA: 0x5e68f08
        public int CalculateRank(int experience)
        {
            return _description.CalculateRankFromExperience(experience);
        }

        // PORTED_RVA: 0x5e68f1c
        public (int, int) CalculateRankBorders(int experience)
        {
            return _description.CalculateRankBordersFromExperience(experience);
        }

        // PORTED_RVA: 0x5e68f30
        public bool CanAddCat()
        {
            return _player.PlayerInventories.Get(CatsAtHomeInventory).FreeCellsCount() > 0;
        }

        // PORTED_RVA: 0x5e69010
        public bool HasCatPlayground(GameManager manager)
        {
            return UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(
                manager.References,
                manager.LocationsManager.GetLocation("home", 0),
                CatPlaygroundBuildingId,
                out _);
        }

        // PORTED_RVA: 0x5e690b8
        public bool CanRemoveCat(ICatInventoryStack catStack)
        {
            if (catStack is CatInventoryStack adultCat)
            {
                return !adultCat.InHouse && !adultCat.Busy;
            }
            return true;
        }

        // PORTED_RVA: 0x5e6914c
        public List<FishGroupInfoDescription> GetFishGroups()
        {
            return _description.FishGroups;
        }

        // PORTED_RVA: 0x5e69164
        public Dictionary<string, IAmount> GetKittenFeedStacks()
        {
            return _description.KittenFeedStacks;
        }

        // PORTED_RVA: 0x5e6917c
        public CatGenerationData GetCatGenerationData(string generationDataKey)
        {
            if (!_description.GenerationData.TryGetValue(generationDataKey, out CatGenerationData generationData))
            {
                generationData = _description.GenerationData["generation_data_default"];
            }
            return generationData;
        }

        // PORTED_RVA: 0x5e69240
        public Dictionary<int, Dictionary<string, IWeightReward>> GetRewardsByRank()
        {
            return _description.RewardsByRank;
        }

        // PORTED_RVA: 0x5e69258
        public string GetBreedId(int breedIndex, int colorIndex)
        {
            return string.Format("{0}_{1}", _description.GetBreed(breedIndex).BreedId, colorIndex);
        }

        // PORTED_RVA: 0x5e692f4
        public Dictionary<string, object> GetAnalyticsAdditionalFields(CatData data)
        {
            List<string> rewards = data.Rewards;
            return new Dictionary<string, object>
            {
                { "sublabel_1", rewards.Count < 1 ? string.Empty : rewards[0] },
                { "sublabel_2", rewards.Count < 2 ? string.Empty : rewards[1] },
                { "sublabel_3", rewards.Count < 3 ? string.Empty : rewards[2] },
                { "sublabel_4", rewards.Count < 4 ? string.Empty : rewards[3] },
                { "sublabel_5", rewards.Count < 5 ? string.Empty : rewards[4] }
            };
        }

        // PORTED_RVA: 0x5e69e1c
        public bool HaveCatsForBreeding()
        {
            bool hasMale = false;
            bool hasFemale = false;
            foreach (IInventoryCell cell in _catInventory.Cells)
            {
                if (cell.IsEmpty())
                {
                    continue;
                }
                if (cell.Stack is KittenInventoryStack)
                {
                    continue;
                }
                CatInventoryStackBase cat = (CatInventoryStackBase)cell.Stack;
                if (cat.Gender == 0)
                {
                    hasMale = true;
                }
                else
                {
                    hasFemale = true;
                }
                if (hasMale && hasFemale)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5e6a354
        public bool TryGetCatByIndex(int index, out CatInventoryStackBase catStack)
        {
            if (index >= 0)
            {
                int total = 0;
                foreach (IInventory part in _catInventory.InventoryParts)
                {
                    if (index < part.Cells.Count)
                    {
                        catStack = (CatInventoryStackBase)part.Cells[index - total].Stack;
                        return true;
                    }
                    total += part.Cells.Count;
                }
            }
            catStack = null;
            return false;
        }

        // PORTED_RVA: 0x5e66824
        public CatInventoryStack GetCat(int index)
        {
            return _player.PlayerInventories.Get(CatsAtHomeInventory).InventoryParts[0].Cells[index].Stack as CatInventoryStack;
        }

        // PORTED_RVA: 0x5e6a7f8
        public CatInventoryStack GenerateCat(CatGenerationData generationData)
        {
            CatData data = GenerateCatData(generationData, false);
            InventoryStackDescription description = _player.References.InventoryStacks[CatStackId];
            IDictionary<string, object> initNode = CatDataToInitNode(data);
            initNode["in_house"] = false;
            initNode["busy"] = false;
            return new CatInventoryStack(CatStackId, description, initNode);
        }

        // PORTED_RVA: 0x5e6b018
        public KittenInventoryStack GenerateKitten(CatData data, string generationDataKey = "generation_data_default")
        {
            InventoryStackDescription description = _player.References.InventoryStacks[KittenStackId];
            IDictionary<string, object> initNode = CatDataToInitNode(data);
            double endTs = _player.TimeNow + _description.KittenGrowTimer.Generate(_player, null);
            initNode["end_ts"] = endTs;
            initNode["generation_data"] = generationDataKey;
            return new KittenInventoryStack(KittenStackId, description, initNode);
        }

        // PORTED_RVA: 0x5e6b288
        public CatInventoryStack GrowKitten(KittenInventoryStack kittenStack)
        {
            IInventories catInventories = _player.PlayerInventories.Get(CatsAtHomeInventory);
            CatInventoryStack newCatStack = GenerateCatFromKitten(kittenStack);
            if (!catInventories.RemoveStack(kittenStack))
            {
                return null;
            }

            InventoriesAddInfo addInfo = catInventories.Add(newCatStack);
            CatInventoryStackBase addedCatStack = (CatInventoryStackBase)addInfo.AddedCellInfo.Cell.Stack;
            int catIndex = GetCatIndexByInventoriesAddInfo(_catInventory, addInfo.AddedCellInfo.Cell);

            Dictionary<string, object> dialogParam = new Dictionary<string, object>
            {
                { "kitten_stack", addedCatStack }
            };
            _player.Context.ModelView.ModalDialogModelView.ShowOverlayDialog(new DialogParams("received_kitten_dialog", dialogParam));

            Dictionary<string, object> analyticsFields = GetAnalyticsAdditionalFields(newCatStack.Data);
            analyticsFields["value_2"] = (newCatStack.Gender + 1).ToString();
            _player.Context.AnalyticsManager.SendKittenGrow(
                GetBreedId(newCatStack.Breed, newCatStack.Color),
                newCatStack.Data.Experience,
                analyticsFields);

            CatGrownUp?.Invoke((catIndex, addedCatStack));
            _description.GrowKittenReward.Award(_player, BuildCatRankArguments(newCatStack.Data.Experience));
            _player.Save();
            return newCatStack;
        }

        // PORTED_RVA: 0x5e6b7bc
        private CatInventoryStack GenerateCatFromKitten(KittenInventoryStack kittenStack)
        {
            CatGenerationData generationData = GetCatGenerationData(kittenStack.GenerationDataKey);
            CatData data = GenerateCatDataFromKitten(kittenStack, generationData);
            InventoryStackDescription description = _player.References.InventoryStacks[CatStackId];
            IDictionary<string, object> initNode = CatDataToInitNode(data);
            initNode["in_house"] = false;
            initNode["busy"] = false;
            return new CatInventoryStack(CatStackId, description, initNode);
        }

        // PORTED_RVA: 0x5e6bd24
        public (bool, IInventoryStack) AddCat(ICatInventoryStack catStack)
        {
            IInventories catInventories = _player.PlayerInventories.Get(CatsAtHomeInventory);
            InventoriesAddInfo addInfo = catInventories.Add(catStack);
            if (addInfo.Result)
            {
                _description.AddCatReward.Award(_player, BuildCatRankArguments(catStack.Data.Experience));
                _player.Save();
            }
            return (addInfo.Result, addInfo.AddedCellInfo.Cell.Stack);
        }

        // PORTED_RVA: 0x5e6c000
        public bool RemoveCat(ICatInventoryStack catStack)
        {
            if (!CanRemoveCat(catStack))
            {
                return false;
            }

            Dictionary<string, object> analyticsFields = GetAnalyticsAdditionalFields(catStack.Data);
            analyticsFields["value_2"] = (catStack.Gender + 1).ToString();
            _player.Context.AnalyticsManager.SendRemoveCat(
                GetBreedId(catStack.Breed, catStack.Color),
                catStack.Data.Experience,
                analyticsFields);

            IInventories catInventories = _player.PlayerInventories.Get(CatsAtHomeInventory);
            if (!catInventories.RemoveStack(catStack))
            {
                return false;
            }

            CatReleased?.Invoke((CatInventoryStackBase)catStack);
            _player.Save();
            return true;
        }

        // PORTED_RVA: 0x5e6c410
        public void ChangeCatHouseStatus(CatInventoryStack catStack, bool inHouse)
        {
            catStack.SetInHouse(inHouse);
            _player.Save();
        }

        // PORTED_RVA: 0x5e6c448
        public void ChangeCatBusyStatus(CatInventoryStack catStack, bool busy)
        {
            catStack.SetBusy(busy);
            if (busy)
            {
                _description.SendCatToWorkReward.Award(_player, BuildCatRankArguments(catStack.Data.Experience));
            }
            _player.Save();
        }

        // PORTED_RVA: 0x5e6b950
        private global::Assets.Core.Models.Arguments.Arguments BuildCatRankArguments(int experience)
        {
            int rank = _description.CalculateRankFromExperience(experience);
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddDouble("cat_rank", rank);
            return arguments;
        }

        // PORTED_RVA: 0x5e6c550
        public void ChangeKittenTimer(KittenInventoryStack kittenStack, double endTs)
        {
            kittenStack.SetEndTs(endTs);
            CatSkippedTimer?.Invoke(kittenStack);
            _player.Save();
        }

        // PORTED_RVA: 0x5e6c5a8
        public double GetSkipByAdsTimeAmount()
        {
            return _description.KittenSkipByAdsTimeAmount.Generate(_player, _player.Context.Arguments);
        }

        // PORTED_RVA: 0x5e6c674
        public void SetName(CatInventoryStackBase stack, string name)
        {
            stack.SetName(name);
            CatChanged?.Invoke(stack);
            _player.Save();
        }

        // PORTED_RVA: 0x5e6c6d0
        public List<(string, IWeightReward, int, int)> GetFeedingRewards(MultiCatHouseWorkbench workbench)
        {
            CatInventoryStack cat = GetCat(workbench.CatIndex);
            int catRank = _description.CalculateRankFromExperience(cat.Experience);
            int segmentIndex = workbench.Description.GetSegmentIndex(workbench.Points);
            int maxRank = Math.Clamp(segmentIndex + (workbench.IsMaxPoints() ? 1 : 0) - 1, 0, catRank);
            List<(string, IWeightReward, int, int)> result = new List<(string, IWeightReward, int, int)>();
            for (int i = 0; i < catRank; i++)
            {
                int chance = 0;
                if (i < maxRank)
                {
                    int chanceIndex = i - maxRank + _description.RewardChances.Count;
                    if (chanceIndex >= 0 && chanceIndex < _description.RewardChances.Count)
                    {
                        chance = _description.RewardChances[chanceIndex];
                    }
                }
                int rank = i + 1;
                if (i < cat.Rewards.Count && !string.IsNullOrEmpty(cat.Rewards[i]))
                {
                    string rewardId = cat.Rewards[i];
                    if (_description.RewardsByRank.TryGetValue(rank, out Dictionary<string, IWeightReward> rankRewards) &&
                        rankRewards.TryGetValue(rewardId, out IWeightReward reward))
                    {
                        result.Add((rewardId, reward, chance, rank));
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5e6ca44
        public IInventoriesGetter GetAutofillInventoriesGetter()
        {
            return _description.FeedKittenAutofillInventoriesGetter;
        }

        // PORTED_RVA: 0x5e6ca5c
        public void AutoFillFeedStacks(KittenInventoryStack kittenStack)
        {
            foreach (CommonInventoriesContext inventoriesContext in _description.FeedKittenAutofillInventoriesGetter.GetInventories(_player))
            {
                foreach (string stackId in _description.KittenFeedStacks.Keys.ToList())
                {
                    IInventoryStack[] stacks = inventoriesContext.Inventories.GetStacksById(stackId).ToArray();
                    for (int i = 0; i < stacks.Length; i++)
                    {
                        if (!CanFeedKitten(kittenStack))
                        {
                            return;
                        }
                        FeedKitten(kittenStack, stacks[i]);
                    }
                    if (!CanFeedKitten(kittenStack))
                    {
                        return;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5e6d708
        public bool HasNeededFeedKittenStacks()
        {
            foreach (CommonInventoriesContext inventoriesContext in _description.FeedKittenAutofillInventoriesGetter.GetInventories(_player))
            {
                foreach (string stackId in _description.KittenFeedStacks.Keys)
                {
                    if (inventoriesContext.Inventories.Contains(stackId))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5e6d05c
        public bool CanFeedKitten(KittenInventoryStack kittenStack)
        {
            return _player.TimeNow <= kittenStack.EndTs;
        }

        // PORTED_RVA: 0x5e6d124
        public void FeedKitten(KittenInventoryStack kittenStack, IInventoryStack feedStack)
        {
            double oldEndTs = kittenStack.EndTs;
            if (oldEndTs <= _player.TimeNow)
            {
                return;
            }

            int stackAmount = feedStack.GetAmount();
            int usedCount = 0;
            double newEndTs = oldEndTs;
            for (int i = 0; i < stackAmount; i++)
            {
                double reduceSeconds = _description.KittenFeedStacks[feedStack.Id].Generate(_player, _player.Context.Arguments);
                newEndTs -= reduceSeconds;
                usedCount++;
                if (newEndTs <= _player.TimeNow)
                {
                    break;
                }
            }

            kittenStack.SetEndTs(newEndTs);
            feedStack.ChangeAmount(-usedCount);
            _player.Context.AnalyticsManager.SendKittenFeed(
                feedStack.Id,
                GetBreedId(kittenStack.Breed, kittenStack.Color),
                (int)(oldEndTs - newEndTs),
                kittenStack.Data.Experience,
                kittenStack.Data.Gender + 1);

            KittenFed?.Invoke(kittenStack);

            global::Assets.Core.Models.Arguments.Arguments rankArguments = BuildCatRankArguments(kittenStack.Data.Experience);
            for (int i = 0; i < usedCount; i++)
            {
                _description.FeedKittenReward.Award(_player, rankArguments);
            }

            _player.Save();
        }

        // PORTED_RVA: 0x5e65eac
        public List<(bool, IWeightReward)> GetCatRewards(CatData catData)
        {
            int rank = _description.CalculateRankFromExperience(catData.Experience);
            List<(bool, IWeightReward)> rewards = new List<(bool, IWeightReward)>();
            for (int i = 0; i < rank; i++)
            {
                int currentRank = i + 1;
                if (i < catData.Rewards.Count &&
                    !string.IsNullOrEmpty(catData.Rewards[i]) &&
                    _description.RewardsByRank.TryGetValue(currentRank, out Dictionary<string, IWeightReward> rankRewards) &&
                    rankRewards.TryGetValue(catData.Rewards[i], out IWeightReward weightReward))
                {
                    rewards.Add((true, weightReward));
                }
                else
                {
                    rewards.Add((false, null));
                }
            }
            return rewards;
        }

        // PORTED_RVA: 0x5e6dc3c
        public double GetKittenTimeToGrow(GameManager manager, KittenInventoryStack stack)
        {
            return stack.EndTs - manager.TsNow.Now;
        }

        // PORTED_RVA: 0x5e6dd08
        public CatIconInfo GetIcon(GameManager manager, CatData catData, bool isKitten = false)
        {
            CatBreedDescription breed = _description.GetBreed(catData.Breed);
            string iconId = !isKitten ? breed.CatIconId : breed.KittenIconId;
            string colorIconId = _description.GetColorIconId(catData.Color);
            bool isFemale = catData.Gender == 1;
            string collarIconId = !isKitten
                ? (isFemale ? breed.CollarIconFemale : breed.CollarIconMale)
                : (isFemale ? breed.KittenCollarIconFemale : breed.KittenCollarIconMale);
            int collarPositionState = !isKitten ? breed.CollarPositionState : breed.KittenCollarPositionState;

            Sprite icon = manager.LoadManager.GetSprite(iconId);
            Sprite colorIcon = manager.LoadManager.GetSprite(colorIconId);
            Sprite collarIcon = manager.LoadManager.GetSprite(collarIconId);
            return new CatIconInfo(icon, colorIcon, collarIcon, collarPositionState, isKitten);
        }

        // PORTED_RVA: 0x5e6de6c
        public async IAwaiter<bool> SkipKittenGrowByAds(string catSkipByAdsActionId, int catIndex)
        {
            IActionDescription action = _player.References.Actions[catSkipByAdsActionId];
            if (!action.Check(_player, null))
            {
                return false;
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddLong("cat_index", catIndex);
            (bool success, IRewardResult _) = await action.MakeAsync(_player, arguments);
            if (success && TryGetCatByIndex(catIndex, out CatInventoryStackBase catStack) && catStack is KittenInventoryStack kittenStack)
            {
                double skipTimeAmount = GetSkipByAdsTimeAmount();
                if (skipTimeAmount > 0.0)
                {
                    ChangeKittenTimer(kittenStack, kittenStack.EndTs - skipTimeAmount);
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5e6df5c
        public CatData GenerateCatDataByParentsData(CatInventoryStackBase maleCatStack, CatInventoryStackBase femaleCatStack, int selectedAppearance, List<int> selectedReward, int kittenExperience)
        {
            int experience = Math.Min(kittenExperience, _description.RankExperienceRanges.Last().Max);
            CatGenerationData defaultData = _description.GenerationData["generation_data_default"];

            CatInventoryStackBase appearanceParent;
            if (selectedAppearance == 0)
            {
                appearanceParent = maleCatStack;
            }
            else if (selectedAppearance == -1)
            {
                appearanceParent = _player.RandomModels[_description.KittenRandom].FromRange(0, 2, true) == 0
                    ? maleCatStack
                    : femaleCatStack;
            }
            else
            {
                appearanceParent = femaleCatStack;
            }

            int breed = appearanceParent.Breed;
            int color = appearanceParent.Color;
            int gender = (int)defaultData.Gender.Generate(_player, null);
            int maxRank = _description.CalculateRankFromExperience(experience);
            string name = PickName(gender);
            List<string> rewards = PickRewardsByParents(maleCatStack, femaleCatStack, maxRank, defaultData, selectedReward);

            return new CatData
            {
                Name = name,
                Gender = gender,
                Breed = breed,
                Color = color,
                Experience = experience,
                Rewards = rewards
            };
        }

        // PORTED_RVA: 0x5e6e2a4
        public string PickName(int gender)
        {
            List<string> names = gender == 1 ? _description.DefaultCatNamesFemale : _description.DefaultCatNamesMale;
            if (names == null || names.Count == 0)
            {
                return string.Empty;
            }

            int index = global::UnityEngine.Random.Range(0, names.Count);
            return LocalizationManager.GetTermTranslation(names[index], true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x5e6e3bc
        private List<string> PickRewardsByParents(CatInventoryStackBase maleCatStack, CatInventoryStackBase femaleCatStack, int maxRank, CatGenerationData generationData, List<int> selectedRewards)
        {
            List<string> rewards = new List<string>();
            for (int i = 0; i < maxRank; i++)
            {
                if (i < selectedRewards.Count && selectedRewards[i] != -1)
                {
                    CatInventoryStackBase parent = selectedRewards[i] == 0 ? maleCatStack : femaleCatStack;
                    rewards.Add(parent.Rewards[i]);
                }
                else
                {
                    rewards.Add(string.Empty);
                }
            }
            return rewards;
        }

        // PORTED_RVA: 0x5e6e5b0
        public void CrossbreedCats(CatData data, CatInventoryStackBase maleCatStack, CatInventoryStackBase femaleCatStack)
        {
            IInventories catInventories = _player.PlayerInventories.Get(CatsAtHomeInventory);
            KittenInventoryStack newKitten = GenerateKitten(data, "generation_data_default");
            if (!catInventories.RemoveStack(maleCatStack))
            {
                return;
            }
            if (!catInventories.RemoveStack(femaleCatStack))
            {
                return;
            }

            InventoriesAddInfo addInfo = catInventories.Add(newKitten);
            KittenInventoryStack addedKitten = (KittenInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
            OpenKittenDialog(addedKitten);

            Dictionary<string, object> analyticsFields = GetAnalyticsAdditionalFields(newKitten.Data);
            analyticsFields["value_2"] = (newKitten.Gender + 1).ToString();
            _player.Context.AnalyticsManager.SendKittenCross(
                GetBreedId(newKitten.Breed, newKitten.Color),
                newKitten.Data.Experience,
                analyticsFields);

            _description.CrossbreedReward.Award(_player, BuildCatRankArguments(newKitten.Data.Experience));
            _player.Save();
        }

        // PORTED_RVA: 0x5e6ea10
        public void OpenKittenDialog(KittenInventoryStack newKittenStack)
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "kitten_stack", newKittenStack }
            };
            _player.Context.ModelView.ModalDialogModelView.ShowOverlayDialog(new DialogParams("received_kitten_dialog", param));
        }

        // PORTED_RVA: 0x5e6a97c
        public CatData GenerateCatData(CatGenerationData generationData, bool skipRewards = false)
        {
            CatGenerationData defaultData = _description.GenerationData["generation_data_default"];
            int gender = (int)(generationData.Gender ?? defaultData.Gender).Generate(_player, null);
            int breed = (int)(generationData.Breed ?? defaultData.Breed).Generate(_player, null);
            int color = (int)(generationData.Color ?? defaultData.Color).Generate(_player, null);
            int rawRank = (int)(generationData.Rank ?? defaultData.Rank).Generate(_player, null);
            int maxPossibleRank = _description.RankExperienceRanges.Length;
            int rank = Math.Clamp(rawRank, 1, maxPossibleRank);
            int experience = GenerateExperience(rank);
            string name = PickName(gender);
            List<string> rewards = skipRewards ? new List<string>() : PickRewards(rank, generationData);

            return new CatData
            {
                Name = name,
                Gender = gender,
                Breed = breed,
                Color = color,
                Experience = experience,
                Rewards = rewards
            };
        }

        // PORTED_RVA: 0x5e6b9f4
        private CatData GenerateCatDataFromKitten(KittenInventoryStack kittenStack, CatGenerationData generationData)
        {
            int gender = kittenStack.Gender;
            int breed = kittenStack.Breed;
            int color = kittenStack.Color;
            int experience = kittenStack.Experience;
            int rawRank = _description.CalculateRankFromExperience(experience);
            int maxPossibleRank = _description.RankExperienceRanges.Length;
            int rank = Math.Clamp(rawRank, 1, maxPossibleRank);
            string name = kittenStack.Name;

            List<string> pickedRewards = PickRewards(rank, generationData);
            List<string> existingRewards = kittenStack.Rewards;
            int rewardCount = Math.Max(existingRewards.Count, pickedRewards.Count);
            List<string> mergedRewards = new List<string>(rewardCount);
            for (int i = 0; i < rewardCount; i++)
            {
                if (i < existingRewards.Count && !string.IsNullOrEmpty(existingRewards[i]))
                {
                    mergedRewards.Add(existingRewards[i]);
                }
                else if (i < pickedRewards.Count)
                {
                    mergedRewards.Add(pickedRewards[i]);
                }
            }

            return new CatData
            {
                Name = name,
                Gender = gender,
                Breed = breed,
                Color = color,
                Experience = experience,
                Rewards = mergedRewards
            };
        }

        // PORTED_RVA: 0x5e6eb68
        private int GenerateExperience(int rank)
        {
            int index = rank - 1;
            if (index < 0 || index >= _description.RankExperienceRanges.Length)
            {
                return 0;
            }
            (int min, int max) = _description.RankExperienceRanges[index];
            float randomValue = _player.RandomModels[_description.KittenExperienceRandom].GetValue01();
            return (int)Math.Round(Math.Pow(randomValue, 6.0) * (max - min) + min);
        }

        // PORTED_RVA: 0x5e6ed54
        private List<string> PickRewards(int maxRank, CatGenerationData generationData)
        {
            List<string> result = new List<string>();
            int perksRandomIndex = Math.Clamp(maxRank, 1, _description.KittenPerksRandomsByRank.Count) - 1;
            string perksRandomId = _description.KittenPerksRandomsByRank[perksRandomIndex];

            for (int i = 0; i < maxRank; i++)
            {
                int rank = i + 1;
                Dictionary<string, IWeightReward> rankRewards = _description.RewardsByRank[rank];
                Dictionary<string, int> overrideWeights = new Dictionary<string, int>();
                if (generationData.RewardOverrides != null && i < generationData.RewardOverrides.Count)
                {
                    overrideWeights.Clear();
                    foreach (CatRewardChance rewardChance in generationData.RewardOverrides[i])
                    {
                        overrideWeights[rewardChance.RewardId] = rewardChance.Weight;
                    }
                }

                string rewardId = PickRewardFromPool(rankRewards, overrideWeights, perksRandomId);
                result.Add(rewardId ?? string.Empty);
            }

            return result;
        }

        // PORTED_RVA: 0x5e6f11c
        private string PickRewardFromPool(Dictionary<string, IWeightReward> rankRewards, Dictionary<string, int> overrideWeights, string perksRandomId)
        {
            List<(float weight, string rewardId)> pool = new List<(float weight, string rewardId)>();
            float totalWeight = 0f;
            foreach (KeyValuePair<string, IWeightReward> pair in rankRewards)
            {
                float weight;
                if (overrideWeights != null && overrideWeights.TryGetValue(pair.Key, out int overrideWeight))
                {
                    weight = overrideWeight;
                }
                else
                {
                    weight = (float)pair.Value.Weight.Generate(_player, null);
                }

                pool.Add((weight, pair.Key));
                totalWeight += weight;
            }

            if (pool.Count == 0 || totalWeight <= 0f)
            {
                return null;
            }

            float roll = _player.RandomModels[perksRandomId].FromRange(0f, totalWeight, true);
            float cumulative = 0f;
            foreach ((float weight, string rewardId) in pool)
            {
                cumulative += weight;
                if (roll < cumulative)
                {
                    return rewardId;
                }
            }

            return pool[pool.Count - 1].rewardId;
        }

        // PORTED_RVA: 0x5e6ad74
        private static Dictionary<string, object> CatDataToInitNode(CatData data)
        {
            return new Dictionary<string, object>
            {
                { "name", data.Name ?? string.Empty },
                { "gender", data.Gender },
                { "breed", data.Breed },
                { "color", data.Color },
                { "experience", data.Experience },
                { "rewards", data.Rewards }
            };
        }

        // PORTED_RVA: 0x5e6f6f8
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
