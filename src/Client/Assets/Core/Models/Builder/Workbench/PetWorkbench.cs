// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.PetWorkbench
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench.ServerAdapter;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Model;
using Assets.Core.Models.PetFeedItem;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Models.Builder.Workbench
{
    public class PetWorkbench : Entity.Entity, IWorkbench, IEntity, IModel, ISerializableObject, IIdentified
    {
        private static class DogsAnalyticsActions
        {
            public static string Free = "free";
            public static string Grow = "grow";
            public static string Open = "open";
            public static string Cross = "cross";
        }

        private readonly PetWorkbenchDescription _description;
        private readonly ITsNow _tsNow;
        private readonly IInventories _inventories;
        private readonly IInventories _feedInventories;
        private readonly Vector3Property _positionProperty;
        private readonly string _guid;
        private readonly List<ChildPetInventoryStack> _childPetInventoryStacks = new List<ChildPetInventoryStack>();
        private double _feed;
        private double _consumption;
        private long _lastUpdateTs;
        private int _inventoryIndex;
        private int _cellIndex;
        private bool _isEnabled;

        public event WorkbenchHandler Changed;
        public event WorkbenchHandler Started;
        public event WorkbenchHandler Stopped;
        public event WorkbenchHandler InventoriesChanged;
        public event Action StartWorkbenchFail;
        public event Action UpdateView;
        public event PetWorkbenchHandler ChildAdded;
        public event PetWorkbenchHandler PetAdded;
        public event PetWorkbenchHandler ChildUpgraded;
        public event PetWorkbenchHandler PetsCoupled;
        public event LocationObjectHandler OnEnter;
        public event LocationObjectHandler OnExit;
        public event LocationObjectHandler OnUse;
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x5e91c44
        public IEnumerable<IInventories> AllInventories
        {
            get
            {
                yield return _feedInventories;
                yield return _inventories;
            }
        }

        // PORTED_RVA: 0x5e91cb8
        public bool Working => _feed > 0.0;

        // PORTED_RVA: 0x5e91cc8
        public bool NeedConfirmBeforeRemove => _feed > 0.0;

        // PORTED_RVA: 0x5e91cd8
        public bool IsEnabled => true;

        // PORTED_RVA: 0x5e91ce0
        public bool IsSkipping => false;

        public string SkipResourceId { get; }

        // PORTED_RVA: 0x5e91cf0
        public IWorkbenchDescription Description => _description;

        // PORTED_RVA: 0x5e91cf8
        public IInventories InputInventories => _feedInventories;

        // PORTED_RVA: 0x5e91d00
        public IInventories OutputInventories => _inventories;

        // PORTED_RVA: 0x5e91d08
        public double LastUpdateTs => _lastUpdateTs;

        public double Progress { get; private set; }

        // PORTED_RVA: 0x5e91d24
        public bool UpdateInProcess => false;

        // PORTED_RVA: 0x5e91d2c
        public string CurrentRecipeId => string.Empty;

        // PORTED_RVA: 0x5e91d44
        public IWorkbenchRecipeDescription Recipe => null;

        public IServerWorkbenchAdapter ServerWorkbenchAdapter { get; }
        public string UId { get; private set; }

        // PORTED_RVA: 0x5e91d64
        public string LocationObjectId => Id;

        // PORTED_RVA: 0x5e91d6c
        public string WorkbenchGuid => _guid;

        // PORTED_RVA: 0x5e91d74
        public double FeedValue => _feed;

        // PORTED_RVA: 0x5e91d7c
        public PetWorkbench(string id, EntityContext context, PetWorkbenchDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context)
        {
            _description = description;
            _tsNow = tsNow;
            ServerWorkbenchAdapter = _description.GetBuildServerAdapter();
            bool ownedInventories = description.Owned || context.Player.IsPlayerStashesLocation();
            _inventories = new Inventories(null, ownedInventories, initNode.TryGetNode("inventories"));
            AddProperty("inventories", _inventories);
            bool ownedFeed = description.Owned || context.Player.IsPlayerStashesLocation();
            _feedInventories = new Inventories(null, ownedFeed, initNode.TryGetNode("feed_inventories"));
            AddProperty("feed_inventories", _feedInventories);
            _feed = initNode.GetDouble("feed", 0.0);
            _consumption = initNode.GetDouble("consumption", 0.0);
            _lastUpdateTs = initNode.GetLong("ts");
            _positionProperty = AddProperty("position", new Vector3Property(Vector3.zero));
            _guid = initNode.GetString("guid", Guid.NewGuid().ToString());
            _isEnabled = initNode.GetBool("enable", true);
        }

        // PORTED_RVA: 0x5e921cc
        public void CreationInit()
        {
            InitInventories(_inventories, _description.OutputInventory);
            InitInventories(_feedInventories, _description.InputInventory);
            _lastUpdateTs = (long)_tsNow.Now;
        }

        // PORTED_RVA: 0x5e924b0
        public async IAwaiter<bool> WaitForCompletion()
        {
            return true;
        }

        // PORTED_RVA: 0x5e922b4
        private void InitInventories(IInventories inventories, string inventoryId)
        {
            InventoryDescription desc = global::Client.Models.References.References.Instance.Inventories[inventoryId];
            inventories.AddInventory(new Inventory(null, inventoryId, 0, desc, inventories.Owned, new Dictionary<string, object>()));
        }

        // PORTED_RVA: 0x5e92560
        public void Attach()
        {
            _inventories.InventoryChanged += OnInventoryChanged;
            _feedInventories.InventoryChanged += OnFeedInventoryChanged;
            Context.Player.PlayerInventories.Get("pets_walk_around").InventoryChanged += OnPetsWalkAroundInventoryChanged;
            Context.Player.PlayerInventories.Get("pets_with_you").InventoryChanged += OnPetsWithYouInventoryChanged;
        }

        // PORTED_RVA: 0x5e928a4
        private void OnPetsWalkAroundInventoryChanged(IInventories inventories)
        {
            RecountConsumption(Context.Player);
        }

        // PORTED_RVA: 0x5e92a34
        private void OnPetsWithYouInventoryChanged(IInventories inventories)
        {
            RecountConsumption(Context.Player);
        }

        // PORTED_RVA: 0x5e92a60
        public void Detach()
        {
            _inventories.InventoryChanged -= OnInventoryChanged;
            _feedInventories.InventoryChanged -= OnFeedInventoryChanged;
            Context.Player.PlayerInventories.Get("pets_walk_around").InventoryChanged -= OnPetsWalkAroundInventoryChanged;
            Context.Player.PlayerInventories.Get("pets_with_you").InventoryChanged -= OnPetsWithYouInventoryChanged;
        }

        // PORTED_RVA: 0x5e92da4
        private void OnInventoryChanged(IInventories inventories)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e92de4
        private void OnFeedInventoryChanged(IInventories inventories)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e92e04
        public void SetBounds(Bounds boundsValue)
        {
            _properties["bounds"] = new BoundsProperty(boundsValue);
        }

        // PORTED_RVA: 0x5e92dc4
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x5e92f20
        public async IAwaiter<bool> Update(double deltaTime = 0.0)
        {
            if (_isEnabled)
            {
                long now = (long)_tsNow.Now;
                long prevTs = _lastUpdateTs;
                _lastUpdateTs = now;
                long elapsed = now - prevTs;
                if (Working && elapsed > 0 && _consumption > 0.0)
                {
                    double prevFeed = _feed;
                    double remaining = prevFeed - _consumption * elapsed;
                    _feed = remaining >= 0.0 ? remaining : 0.0;
                    _childPetInventoryStacks.Clear();
                    _childPetInventoryStacks.AddRange(_inventories.GetStacksByTag<ChildPetInventoryStack>(_description.ChildPetStackTag));
                    foreach (ChildPetInventoryStack stack in _childPetInventoryStacks)
                    {
                        if (!stack.CheckGrown())
                        {
                            double growthSpeed = _description.GrowthPointsSpeedAmount.Generate(Context.Player);
                            stack.Grow(((prevFeed - _feed) / _consumption) * growthSpeed);
                        }
                    }
                    if (_feed <= 0.0)
                    {
                        CallStop();
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5e92fe8
        public InventoriesAddInfo AddChildPet(GameManager manager, PetBoxInventoryStack stack)
        {
            Player player = manager.Player;
            PetBoxInventoryStackDescription boxDesc = stack.Description;
            ChildPetInventoryStackDescription childDesc = player.References.InventoryStacks.Get<ChildPetInventoryStackDescription>(boxDesc.Stack);
            ChildPetInventoryStack childStack = new ChildPetInventoryStack(boxDesc.Stack, childDesc, new Dictionary<string, object>());
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddDouble("gender", stack.Gender);
            args.AddDouble("rank", stack.Rank);
            args.AddDouble("max_rank", stack.MaxRank);
            childStack.SetGender((int)boxDesc.GenderAmount.Generate(player, args));
            childStack.SetRank((int)boxDesc.RankAmount.Generate(player, args));
            childStack.SetMaxRank((int)boxDesc.MaxRankAmount.Generate(player, args));
            InventoriesAddInfo addInfo = _inventories.Add(childStack);
            if (addInfo.AddedCellInfo != null)
            {
                Arguments.Arguments rewardArgs = new Arguments.Arguments();
                rewardArgs.AddEntity("workbench", this);
                rewardArgs.AddString("inventories", "inventories");
                rewardArgs.AddLong("inventory_part", addInfo.AddedCellInfo.PartIndex);
                rewardArgs.AddLong("cell_index", addInfo.AddedCellInfo.CellIndex);
                rewardArgs.AddString("color", stack.Color);
                boxDesc.Reward.Award(player, rewardArgs);
            }
            SendDogAnalytics(manager.AnalyticsManager, childStack, DogsAnalyticsActions.Open);
            _description.TrackAddChildPetReward.Award(player, player.Context.Arguments);
            RecountConsumption(player);
            CallChildAdded(addInfo.AddedCellInfo);
            return addInfo;
        }

        // PORTED_RVA: 0x5e936c0
        private void SendDogAnalytics(AnalyticsManager analyticsManager, IPetInventoryStack stack, string action)
        {
            PetInventoryStackDescription petDesc = stack.PetDescription;
            analyticsManager.CustomTrack(true, true, "dogs_2", action, petDesc.Breed, stack.Rank, stack.Gender.ToString());
        }

        // PORTED_RVA: 0x5e938c0
        public PetInventoryStack AddPet(Player player, string stackId, int gender, int rank)
        {
            PetInventoryStackDescription petDesc = player.References.InventoryStacks.Get<PetInventoryStackDescription>(stackId);
            PetInventoryStack petStack = new PetInventoryStack(stackId, petDesc, new Dictionary<string, object>());
            petStack.SetGender(gender);
            petStack.SetRank(rank);
            InventoriesAddInfo addInfo = _inventories.Add(petStack);
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("workbench", this);
            args.AddString("inventories", "inventories");
            args.AddLong("inventory_part", addInfo.AddedCellInfo.PartIndex);
            args.AddLong("cell_index", addInfo.AddedCellInfo.CellIndex);
            _description.AddPetReward.Award(player, args);
            SendDogAnalytics(player.Context.AnalyticsManager, petStack, DogsAnalyticsActions.Open);
            _description.TrackAddPetReward.Award(player, player.Context.Arguments);
            RecountConsumption(player);
            CallPetAdded(addInfo.AddedCellInfo);
            return (PetInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
        }

        // PORTED_RVA: 0x5e928d0
        public void RecountConsumption(IEntity player)
        {
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("player", player);
            args.AddEntity("workbench", this);
            double newConsumption = _description.ConsumptionAmount.Generate(player, args);
            if (newConsumption == _consumption)
            {
                return;
            }
            _consumption = newConsumption;
            UpdateFeedTime(player);
        }

        // PORTED_RVA: 0x5e93eec
        public PetInventoryStack UpgradePet(Player player, int inventoryIndex, int cellIndex)
        {
            IInventoryCell cell = _inventories.InventoryParts[inventoryIndex].Cells[cellIndex];
            ChildPetInventoryStack childStack = (ChildPetInventoryStack)cell.Stack;
            string petStackId = childStack.Description.PetStack;
            PetInventoryStackDescription petDesc = player.References.InventoryStacks.Get<PetInventoryStackDescription>(petStackId);
            PetInventoryStack petStack = new PetInventoryStack(petStackId, petDesc, new Dictionary<string, object>());
            petStack.SetGender(childStack.Gender);
            petStack.SetColor(childStack.Color);
            petStack.SetName(childStack.Name);
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddDouble("rank", childStack.Rank);
            args.AddDouble("max_rank", childStack.MaxRank);
            args.AddString("inventories", "inventories");
            args.AddString("pet_breed", petStack.Description.Breed);
            args.AddEntity("workbench", this);
            args.AddLong("inventory_part", inventoryIndex);
            args.AddLong("cell_index", cellIndex);
            args.AddLong("gender", childStack.Gender);
            petStack.SetRank((int)_description.UpgradeRankAmount.Generate(player, args));
            foreach (string perk in childStack.Perks)
            {
                petStack.AddPerk(perk);
            }
            cell.Clear();
            cell.Add(petStack);
            args.AddDouble("pet_rank", petStack.Rank);
            _description.UpgradeReward.Award(player, args);
            SendDogAnalytics(player.Context.AnalyticsManager, petStack, DogsAnalyticsActions.Grow);
            _description.TrackUpgradeReward.Award(player, new Arguments.Arguments());
            RecountConsumption(player);
            CallChildUpgraded(new InventoryCellInfo(inventoryIndex, cellIndex, cell));
            return (PetInventoryStack)cell.Stack;
        }

        // PORTED_RVA: 0x5e94afc
        public void SkipChildPetTime(int inventoryIndex, int cellIndex)
        {
            ChildPetInventoryStack childStack = (ChildPetInventoryStack)_inventories.InventoryParts[inventoryIndex].Cells[cellIndex].Stack;
            childStack.GrowthPoints.SetAmount(childStack.GrowthPoints.GetAmount() + childStack.GrowthPoints.Maximum * _description.AdsTimerSkip);
        }

        // PORTED_RVA: 0x5e94da8
        public double GetSkipUpgradeAmount(Player player, int inventoryIndex, int cellIndex)
        {
            IArguments args = GetArgs(inventoryIndex, cellIndex);
            return GetSkipSyncPriceDescription(player).GetAmount(player, args);
        }

        // PORTED_RVA: 0x5e94ff4
        public bool CheckSkipUpgrade(Player player, int inventoryIndex, int cellIndex)
        {
            IArguments args = GetArgs(inventoryIndex, cellIndex);
            return GetSkipSyncPriceDescription(player).Check(player, args);
        }

        // PORTED_RVA: 0x5e950d4
        public ChildPetInventoryStack GetInventoryStack(int inventoryIndex, int cellIndex)
        {
            return _inventories.InventoryParts[inventoryIndex].Cells[cellIndex].Stack as ChildPetInventoryStack;
        }

        // PORTED_RVA: 0x5e94e88
        private IArguments GetArgs(int inventoryIndex, int cellIndex)
        {
            ChildPetInventoryStack stack = GetInventoryStack(inventoryIndex, cellIndex);
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddDouble("value", stack.GrowthPoints.GetAmount());
            args.AddDouble("maximum", stack.GrowthPoints.Maximum);
            return args;
        }

        // PORTED_RVA: 0x5e94f88
        public ISyncPrice GetSkipSyncPriceDescription(Player player)
        {
            return player.References.SyncPrices[_description.SkipUpgradePriceId];
        }

        // PORTED_RVA: 0x5e95310
        public InventoriesAddInfo CouplePets(GameManager manager, IInventoryCell pet1Cell, IInventoryCell pet2Cell, IInventoryCell parentPerksCell)
        {
            Player player = manager.Player;
            PetInventoryStack pet1 = (PetInventoryStack)pet1Cell.Stack;
            PetInventoryStack pet2 = (PetInventoryStack)pet2Cell.Stack;
            string childStackId = pet1.Description.ChildStack;
            ChildPetInventoryStackDescription childDesc = global::Client.Models.References.References.Instance.InventoryStacks.Get<ChildPetInventoryStackDescription>(childStackId);
            ChildPetInventoryStack childStack = new ChildPetInventoryStack(childStackId, childDesc, new Dictionary<string, object>());
            childStack.SetGender((int)_description.ChildGenderAmount.Generate(player));
            if (parentPerksCell != null)
            {
                PetInventoryStack perksPet = (PetInventoryStack)parentPerksCell.Stack;
                childStack.SetPerks(perksPet.Perks);
            }
            childStack.SetRank(pet1.Rank);
            Arguments.Arguments maxRankArgs = new Arguments.Arguments();
            maxRankArgs.AddDouble("rank", pet1.Rank);
            childStack.SetMaxRank((int)_description.CouplingMaxRankAmount.Generate(player, maxRankArgs));
            player.DogsModel.TryRemovePlayerDog(pet1);
            player.DogsModel.TryRemovePlayerDog(pet2);
            pet1Cell.Clear();
            pet2Cell.Clear();
            InventoriesAddInfo addInfo = _inventories.Add(childStack);
            Arguments.Arguments rewardArgs = new Arguments.Arguments();
            rewardArgs.AddEntity("workbench", this);
            rewardArgs.AddString("inventories", "inventories");
            rewardArgs.AddLong("inventory_part", addInfo.AddedCellInfo.PartIndex);
            rewardArgs.AddLong("cell_index", addInfo.AddedCellInfo.CellIndex);
            rewardArgs.AddString("pet1_color", pet1.Color);
            rewardArgs.AddString("pet2_color", pet2.Color);
            rewardArgs.AddDouble("parents_rank", pet1.Rank);
            rewardArgs.AddString("pet_breed", pet1.Description.Breed);
            rewardArgs.AddLong("rank_pet", childStack.Rank);
            rewardArgs.AddLong("gender", childStack.Gender);
            _description.CouplingReward.Award(player, rewardArgs);
            SendDogAnalytics(player.Context.AnalyticsManager, childStack, DogsAnalyticsActions.Cross);
            _description.TrackCouplingReward.Award(player, new Arguments.Arguments());
            RecountConsumption(player);
            CallPetsCoupled(addInfo.AddedCellInfo);
            return addInfo;
        }

        // PORTED_RVA: 0x5e95d8c
        public void RemovePet(GameManager manager, int inventoryIndex, int cellIndex)
        {
            IInventoryCell cell = _inventories.InventoryParts[inventoryIndex].Cells[cellIndex];
            IPetInventoryStack petStack = (IPetInventoryStack)cell.Stack;
            SendDogAnalytics(manager.AnalyticsManager, petStack, DogsAnalyticsActions.Free);
            _description.TrackRemoveReward.Award(manager.Player, new Arguments.Arguments());
            manager.Player.DogsModel.TryRemovePlayerDog(petStack);
            cell.Clear();
            RecountConsumption(manager.Player);
        }

        // PORTED_RVA: 0x5e96174
        public void Feed(Player player)
        {
            var feedItems = player.References.PetFeedItems;
            double oldFeed = _feed;
            for (int i = 0; i < _feedInventories.InventoryParts.Count; i++)
            {
                IInventory inventory = _feedInventories.InventoryParts[i];
                for (int j = 0; j < inventory.Cells.Count; j++)
                {
                    IInventoryCell cell = inventory.Cells[j];
                    IInventoryStack stack = cell.Stack;
                    PetFeedItemDescription feedItemDesc = feedItems[stack.GetDescription().Id];
                    int amount = stack.GetAmount();
                    _feed += feedItemDesc.Feed.Generate(player) * amount;
                    for (int k = 0; k < amount; k++)
                    {
                        feedItemDesc.Reward.Award(player);
                    }
                    Arguments.Arguments trackArgs = new Arguments.Arguments();
                    trackArgs.AddLong("stack_amount", amount);
                    feedItemDesc.AnalyticTrackReward.Award(player, trackArgs);
                    cell.Clear();
                }
            }
            if (oldFeed <= 0.0 && _feed > 0.0)
            {
                _lastUpdateTs = (long)_tsNow.Now;
            }
            UpdateFeedTime(player);
            RecountConsumption(player);
            CallStart();
        }

        // PORTED_RVA: 0x5e96958
        private void CallStart()
        {
            Started?.Invoke(this);
        }

        // PORTED_RVA: 0x5e96978
        private void CallStop()
        {
            Stopped?.Invoke(this);
        }

        // PORTED_RVA: 0x5e96998
        public void CallUpdateView()
        {
            UpdateView?.Invoke();
        }

        // PORTED_RVA: 0x5e938a0
        private void CallChildAdded(InventoryCellInfo cellInfo)
        {
            if (cellInfo != null)
            {
                ChildAdded?.Invoke(cellInfo);
            }
        }

        // PORTED_RVA: 0x5e93d98
        private void CallPetAdded(InventoryCellInfo cellInfo)
        {
            if (cellInfo != null)
            {
                PetAdded?.Invoke(cellInfo);
            }
        }

        // PORTED_RVA: 0x5e94adc
        private void CallChildUpgraded(InventoryCellInfo cellInfo)
        {
            if (cellInfo != null)
            {
                ChildUpgraded?.Invoke(cellInfo);
            }
        }

        // PORTED_RVA: 0x5e95d6c
        private void CallPetsCoupled(InventoryCellInfo cellInfo)
        {
            if (cellInfo != null)
            {
                PetsCoupled?.Invoke(cellInfo);
            }
        }

        // PORTED_RVA: 0x5e93db8
        private void UpdateFeedTime(IEntity player)
        {
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddDouble("feed_time", GetFeedEndTs());
            _description.FeedReward.Award(player, args);
        }

        // PORTED_RVA: 0x5e969b4
        private double GetFeedEndTs()
        {
            return _consumption > 0.0 ? _feed / _consumption + _lastUpdateTs : 0.0;
        }

        // PORTED_RVA: 0x5e969dc
        public double GetInverseProgress()
        {
            return 0.0;
        }

        // PORTED_RVA: 0x5e969e4
        public double GetClampProgress()
        {
            return 0.0;
        }

        // PORTED_RVA: 0x5e969ec
        public double GetRecipeTime()
        {
            return 0.0;
        }

        // PORTED_RVA: 0x5e969f4
        public bool IsEmpty()
        {
            return _inventories.IsEmpty();
        }

        // PORTED_RVA: 0x5e96a98
        public int SkipPriceAmount()
        {
            return 0;
        }

        // PORTED_RVA: 0x5e96aa0
        public async IAwaiter<WorkbenchSkipAvailabilityData> CheckSkip()
        {
            await Update();
            if (!CheckAward())
            {
                return new WorkbenchSkipAvailabilityData(false, (false, CheckSkipPrice()), false, false);
            }
            bool canAds = false;
            if (Context.References.Actions.TryGetValue(_description.SkipByAdsAction, out IActionDescription action))
            {
                canAds = action.Check(Context.Player);
            }
            return new WorkbenchSkipAvailabilityData(true, (false, CheckSkipPrice()), canAds, false);
        }

        // PORTED_RVA: 0x5e96b68
        public void SetParameters(int inventoryIndex, int cellIndex)
        {
            _inventoryIndex = inventoryIndex;
            _cellIndex = cellIndex;
        }

        // PORTED_RVA: 0x5e96b74
        public async IAwaiter<bool> SkipByAds()
        {
            WorkbenchSkipAvailabilityData availability = await CheckSkip();
            if (!availability.SkipByAdsAvailable)
            {
                return false;
            }
            IActionDescription action = Context.References.Actions[_description.SkipByAdsAction];
            Arguments.Arguments args = new Arguments.Arguments();
            args.AddString("sublabel", _description.Id);
            args.AddLong("inventory_index", _inventoryIndex);
            args.AddLong("cell_index", _cellIndex);
            (bool success, _) = await action.MakeAsync(Context.Player, args);
            if (!success)
            {
                return false;
            }
            return await Skip();
        }

        // PORTED_RVA: 0x5e96c3c
        public async IAwaiter<bool> SkipForFree()
        {
            return false;
        }

        // PORTED_RVA: 0x5e96cec
        public int GetFreeSkipsCount()
        {
            return 0;
        }

        // PORTED_RVA: 0x5e96cf4
        public bool CheckSkipPrice()
        {
            return false;
        }

        // PORTED_RVA: 0x5e96cfc
        public async IAwaiter<bool> StopWork(bool force = false)
        {
            return true;
        }

        // PORTED_RVA: 0x5e96dac
        public async IAwaiter<bool> SyncRecipe()
        {
            return true;
        }

        // PORTED_RVA: 0x5e96e5c
        public async IAwaiter<bool> Skip()
        {
            return true;
        }

        // PORTED_RVA: 0x5e96f0c
        public void UpdateRecipe()
        {
        }

        // PORTED_RVA: 0x5e96f10
        public StopWorkbenchState GetStatusStop()
        {
            if (_feed <= 0.0)
            {
                return StopWorkbenchState.Stopped;
            }
            return _feed >= _consumption ? StopWorkbenchState.ItemsFull : StopWorkbenchState.StackEmpty;
        }

        // PORTED_RVA: 0x5e96f3c
        public double GetStopTs()
        {
            if (_feed <= 0.0)
            {
                return -1.0;
            }
            return (_consumption != 0.0 ? _feed / _consumption : 0.0) + _lastUpdateTs;
        }

        // PORTED_RVA: 0x5e96f6c
        public bool CheckAward()
        {
            return true;
        }

        // PORTED_RVA: 0x5e96f74
        public void Disable()
        {
            _isEnabled = false;
        }

        // PORTED_RVA: 0x5e96f7c
        public void Enable()
        {
            _isEnabled = true;
        }

        // PORTED_RVA: 0x5e96f88
        public void SetBounds(BoundsProperty boundsValue)
        {
            _properties["bounds"] = boundsValue;
        }

        // PORTED_RVA: 0x5e97050
        public void SetPosition(Vector3 transformPosition)
        {
            _positionProperty.Value = transformPosition;
        }

        // PORTED_RVA: 0x6799fa8
        public T GetProperty<T>(string key)
        {
            return (T)_properties[key];
        }

        // PORTED_RVA: 0x5e9706c
        public void SetUId(string uid)
        {
            UId = uid;
        }

        // PORTED_RVA: 0x5e97074
        public bool CallEnter(ILocationObject owner)
        {
            return OnEnter != null && OnEnter(owner);
        }

        // PORTED_RVA: 0x5e97094
        public bool CallExit(ILocationObject owner)
        {
            return OnExit != null && OnExit(owner);
        }

        // PORTED_RVA: 0x5e970b4
        public bool CallUse(ILocationObject owner)
        {
            return OnUse != null && OnUse(owner);
        }

        // PORTED_RVA: 0x5e970d4
        public bool CallAttack(ILocationObject owner)
        {
            return OnAttack != null && OnAttack(owner);
        }

        // PORTED_RVA: 0x5e970f4
        public void SetFeedValue(double feed)
        {
            double oldFeed = _feed;
            _feed = feed;
            if (feed > 0.0 && oldFeed <= 0.0)
            {
                _lastUpdateTs = (long)_tsNow.Now;
                UpdateFeedTime(Context.Player);
                RecountConsumption(Context.Player);
                CallStart();
            }
        }

        // PORTED_RVA: 0x5e97238
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("guid", _guid);
            writer.NextValue();
            writer.WriteKeyValue("inventories", _inventories);
            writer.NextValue();
            writer.WriteKeyValue("feed_inventories", _feedInventories);
            writer.NextValue();
            writer.WriteKeyValue("feed", _feed);
            writer.NextValue();
            writer.WriteKeyValue("consumption", _consumption);
            writer.NextValue();
            writer.WriteKeyValue("ts", _lastUpdateTs);
            writer.NextValue();
            writer.WriteKeyValue("enable", _isEnabled);
            writer.WriteDictionaryEnd();
        }
    }
}
