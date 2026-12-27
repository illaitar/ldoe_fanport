// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.RewardExecutor;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;
using Extensions;
using Models.Model.GlobalTimers;
using UnityEngine.Pool;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractsViewModel
    {
        private const int MaxProgress = 8;
        private readonly GameManager _manager;
        private readonly IGlobalTimer _globalTimer;
        private readonly IRandomModel _random;
        private readonly PlayerStorageModel _storage;
        private readonly Dictionary<int, List<DeliveryContractViewDescription>> _simpleContractsByDifficulties = new Dictionary<int, List<DeliveryContractViewDescription>>();
        private readonly Dictionary<int, List<DeliveryContractViewDescription>> _seasonContractsByDifficulties = new Dictionary<int, List<DeliveryContractViewDescription>>();
        private List<int> _simpleDifficulties;

        // PORTED_RVA: 0x51f739c
        // PORTED_RVA: 0x51f7530
        public event Action SlotsChanged;

        // PORTED_RVA: 0x51ff4d0
        // PORTED_RVA: 0x51ff56c
        public event Action ContractsChanged;

        // PORTED_RVA: 0x51fbf7c
        // PORTED_RVA: 0x51fc17c
        public event Action<DeliveryContractsState> StateChanged;

        // PORTED_RVA: 0x51ff608
        // PORTED_RVA: 0x51ff610
        public bool CanFinalize { get; private set; }

        // PORTED_RVA: 0x51ff618
        // PORTED_RVA: 0x51ff620
        public int CurrentEventIndex { get; private set; }

        // PORTED_RVA: 0x51ff628
        // PORTED_RVA: 0x51ff630
        public string CurrentContract { get; private set; }

        // PORTED_RVA: 0x51ff638
        // PORTED_RVA: 0x51ff640
        public DeliveryContractsState State { get; private set; }

        // PORTED_RVA: 0x51ff648
        public List<string> ActiveContracts { get; }

        // PORTED_RVA: 0x51ff650
        // PORTED_RVA: 0x51ff658
        public List<bool> Slots { get; private set; }

        // PORTED_RVA: 0x51ff660
        // PORTED_RVA: 0x51ff668
        public List<string> Events { get; private set; }

        // PORTED_RVA: 0x51ff670
        public List<(int, string, int)> RewardItems { get; }

        // PORTED_RVA: 0x51ff678
        public DeliveryViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x51fd4ac
        public DeliveryContractsViewModel(GameManager manager, DeliveryViewDescription viewDescription)
        {
            _manager = manager;
            ViewDescription = viewDescription;
            CacheAllContractsBySeasonAndDifficulty();
            _globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[ViewDescription.GlobalTimerId];
            _random = _manager.Player.RandomModels[ViewDescription.RandomId];
            _storage = _manager.Player.PlayerStorages.GetModel(ViewDescription.PlayerStorageId);
            CanFinalize = _storage.PropertiesNode.GetBool("can_finalize", false);
            CurrentContract = _storage.PropertiesNode.GetString("current_contract", "");
            State = (DeliveryContractsState)_storage.PropertiesNode.GetInt("state", 0);
            CurrentEventIndex = _storage.PropertiesNode.GetInt("current_event_index", 0);
            Events = _storage.PropertiesNode.GetStringList("events");
            ActiveContracts = _storage.PropertiesNode.GetStringList("contracts");
            Slots = _storage.PropertiesNode.GetBoolList("slots");
            if (Slots.Count == 0)
            {
                Slots = EmptySlots();
            }

            List<int> states = _storage.PropertiesNode.GetIntList("reward_items_states");
            if (states.Count == 0)
            {
                states = new List<int> { 0, 0, 0 };
            }

            List<int> amounts = _storage.PropertiesNode.GetIntList("reward_items_amount");
            if (amounts.Count == 0)
            {
                amounts = new List<int> { 0, 0, 0 };
            }

            List<string> stacks = _storage.PropertiesNode.GetStringList("reward_items_stacks");
            if (stacks == null)
            {
                stacks = new List<string> { string.Empty, string.Empty, string.Empty };
            }
            if (stacks.Count == 0)
            {
                stacks = new List<string> { string.Empty, string.Empty, string.Empty };
            }

            RewardItems = new List<(int, string, int)>(3);
            for (int i = 0; i < 3; i++)
            {
                RewardItems.Add((states[i], stacks[i], amounts[i]));
            }
        }

        // PORTED_RVA: 0x51ffb48
        private void SaveRewardItems()
        {
            List<int> states = new List<int>(3);
            List<int> amounts = new List<int>(3);
            List<string> stacks = new List<string>(3);
            foreach ((int state, string stack, int amount) in RewardItems)
            {
                states.Add(state);
                stacks.Add(stack);
                amounts.Add(amount);
            }
            _storage.SetProperty("reward_items_states", states);
            _storage.SetProperty("reward_items_amount", amounts);
            _storage.SetProperty("reward_items_stacks", stacks);
        }

        // PORTED_RVA: 0x51fff38
        private void ClearRewardItems()
        {
            List<int> states = new List<int> { 0, 0, 0 };
            List<int> amounts = new List<int> { 0, 0, 0 };
            List<string> stacks = new List<string> { string.Empty, string.Empty, string.Empty };
            RewardItems.Clear();
            for (int i = 0; i < 3; i++)
            {
                RewardItems.Add((states[i], stacks[i], amounts[i]));
            }
            _storage.SetProperty("reward_items_states", states);
            _storage.SetProperty("reward_items_amount", amounts);
            _storage.SetProperty("reward_items_stacks", stacks);
        }

        // PORTED_RVA: 0x51ff824
        private static List<bool> EmptySlots()
        {
            return new List<bool> { false, false, false, false, false, false, false, false };
        }

        // PORTED_RVA: 0x51f6de4
        public bool CanStart()
        {
            return Slots.Any(slot => slot);
        }

        // PORTED_RVA: 0x52005d4
        public bool CheckStartRequirement()
        {
            return ViewDescription.Contracts[CurrentContract].StartRequirement.Check(_manager.Player);
        }

        // PORTED_RVA: 0x52006c8
        public void SetBox(int index, int syncPriceAmount)
        {
            Slots[index] = true;
            _storage.SetProperty("slots", Slots);
            TryToSendAddPremiumBoxAnalytics(index, syncPriceAmount);
            SlotsChanged?.Invoke();
        }

        // PORTED_RVA: 0x52007a8
        private void TryToSendAddPremiumBoxAnalytics(int index, int syncPriceAmount)
        {
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            if (ViewDescription.CargoPremiumBoxId == contract.CargoAssociations[index])
            {
                DeliveryContractCargoSlotViewDescription _ = ViewDescription.CargoSlots[index];
                _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "premium_add", contract.Id, syncPriceAmount, ViewDescription.CargoPremiumBoxId);
            }
        }

        // PORTED_RVA: 0x52008f4
        private void CallSlotsChanged()
        {
            SlotsChanged?.Invoke();
        }

        // PORTED_RVA: 0x5200910
        public void CallComplete()
        {
            CanFinalize = true;
            _storage.SetProperty("can_finalize", true);
        }

        // PORTED_RVA: 0x5200984
        public void SelectContract(string value)
        {
            Slots = EmptySlots();
            _storage.SetProperty("slots", Slots);
            DeliveryContractViewDescription contract = ViewDescription.Contracts[value];
            _manager.References.Rewards[contract.StartRewardId].Reward.Award(_manager.Player);
            ChangeCurrentContract(value);
            double rewardAmount = _manager.Player.Resources[contract.RewardResourceId].GetAmount();
            _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "activated", contract.Id, (int)rewardAmount, string.Empty);
            ChangeState(DeliveryContractsState.Prepare);
        }

        // PORTED_RVA: 0x51f6f48
        public void CancelPreparing()
        {
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            double rewardAmount = _manager.Player.Resources[contract.RewardResourceId].GetAmount();
            _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "canceled", contract.Id, (int)rewardAmount, string.Empty);
            _manager.References.Rewards[contract.CancelRewardId].Reward.Award(_manager.Player);
            ChangeCurrentContract(null);
            ChangeState(DeliveryContractsState.Selection);
        }

        // PORTED_RVA: 0x51f8e24
        public void FinalizeContract()
        {
            IInventories inventories = _manager.Player.PlayerInventories.Get(ViewDescription.PlayerInventoryId);
            IInventories characterInventories = _manager.Player.Character.Inventories;
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            using (ListPool<(string, int)>.Get(out List<(string, int)> stacksDataList))
            {
                foreach (IInventory part in inventories.InventoryParts)
                {
                    foreach (IInventoryCell cell in part.Cells)
                    {
                        if (!cell.IsEmpty())
                        {
                            string stackId = cell.Stack.GetDescription().Id;
                            int amount = cell.Stack.GetAmount();
                            stacksDataList.Add((stackId, amount));
                            characterInventories.Add(cell.Stack);
                            _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "bonus_item", contract.Id, amount, stackId);
                        }
                    }
                }
                inventories.ClearCells();
                Arguments args = new Arguments();
                args.AddEntity("player", _manager.Player);
                IReward reward = _manager.References.Rewards[contract.RewardId].Reward;
                double rewardAmount = _manager.Player.Resources[contract.RewardResourceId].GetAmount();
                (int, int) boxes = GetBoxesValues(contract);
                _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "complete", contract.Id, (int)rewardAmount, string.Format("{0}_{1}", boxes.Item1, boxes.Item2));
                TryToShowGetRewardsDialog(reward, stacksDataList);
                reward.Award(_manager.Player, args);
                CanFinalize = false;
                _storage.SetProperty("can_finalize", false);
                ChangeCurrentContract(null);
                ChangeState(DeliveryContractsState.Selection);
            }
        }

        // PORTED_RVA: 0x5200e54
        private (int, int) GetBoxesValues(DeliveryContractViewDescription contractViewDescription)
        {
            int regularBoxes = 0;
            int premiumBoxes = 0;
            for (int i = 0; i < Slots.Count && i < contractViewDescription.CargoAssociations.Count; i++)
            {
                if (Slots[i])
                {
                    if (contractViewDescription.CargoAssociations[i] == ViewDescription.CargoPremiumBoxId)
                    {
                        premiumBoxes++;
                    }
                    else
                    {
                        regularBoxes++;
                    }
                }
            }
            return (regularBoxes, premiumBoxes);
        }

        // PORTED_RVA: 0x5200f9c
        private void TryToShowGetRewardsDialog(IReward contractReward, List<(string, int)> stacksDataList)
        {
            if (!ViewDescription.ShowClaimedRewards)
            {
                return;
            }

            List<SingleRewardInfo> infoList = FactoryManager.Factory.Build<IRewardInfo>(contractReward.Type, _manager, contractReward).GetInfo().ToList();
            foreach (SingleRewardInfo info in infoList)
            {
                info.SetRewardType(RewardType.Currency);
            }

            foreach ((string stackId, int amount) in stacksDataList)
            {
                InventoryStackView stackView = _manager.References.InventoryStackViews[stackId];
                SingleRewardInfo info = new SingleRewardInfo(stackView.Id, stackView.Sprite, amount, stackView.Name, stackView.Description, showAmount: true);
                info.SetInventoryStack(_manager.References.GetInventoryStack(stackId, 1));
                info.SetRank(SingleRewardBuilderHelper.CalculateRank(_manager, stackId));
                infoList.Add(info);
            }

            if (infoList.Count > 0)
            {
                RewardInfoExecutorController executor = new RewardInfoExecutorController(infoList);
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "executor", executor },
                    { "first_block_rewards_title_term", _manager.References.DeliveryContractsView.CompleteRouteRewardsDialogTitle },
                    { "label", _manager.References.DeliveryContractsView.CompleteRouteRewardsDialogCurrencyTerm },
                    { "show_buttons", false },
                    { "notify_term", _manager.References.DeliveryContractsView.CompleteRouteRewardsDialogNotify }
                };
                _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("get_rewards_queue", param));
            }
        }

        // PORTED_RVA: 0x51f8cbc
        public bool CheckInventory()
        {
            IInventories inventories = _manager.Player.PlayerInventories.Get(ViewDescription.PlayerInventoryId);
            int freeCells = _manager.Player.Character.Inventories.FreeCellsCount();
            int occupiedCells = inventories.OccupiedCellsCount();
            return occupiedCells <= freeCells;
        }

        // PORTED_RVA: 0x51fee04
        public global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction GetInsuranceAction()
        {
            if (string.IsNullOrEmpty(CurrentContract))
            {
                return _manager.References.SyncActions[ViewDescription.InsuranceActionId];
            }
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            string actionId = string.IsNullOrEmpty(contract.OverrideInsuranceActionId)
                ? ViewDescription.InsuranceActionId
                : contract.OverrideInsuranceActionId;
            return _manager.References.SyncActions[actionId];
        }

        // PORTED_RVA: 0x5200db8
        private void ChangeState(DeliveryContractsState state)
        {
            State = state;
            _storage.SetProperty("state", (int)state);
            StateChanged?.Invoke(state);
        }

        // PORTED_RVA: 0x5200d38
        private void ChangeCurrentContract(string value)
        {
            CurrentContract = value;
            _storage.SetProperty("current_contract", CurrentContract);
        }

        // PORTED_RVA: 0x52017a8
        public void StartDelivery()
        {
            GenerateEvents();
            ClearRewardItems();
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            double rewardAmount = _manager.Player.Resources[contract.RewardResourceId].GetAmount();
            (int, int) boxes = GetBoxesValues(contract);
            _manager.AnalyticsManager.CustomTrack(true, true, ViewDescription.AnalyticsCategory, "start", contract.Id, (int)rewardAmount, string.Format("{0}_{1}", boxes.Item1, boxes.Item2));
            ChangeState(DeliveryContractsState.Delivery);
        }

        // PORTED_RVA: 0x51fef2c
        public double GetRemainingTimeToDeliveryReset()
        {
            return _globalTimer.GetActivityInfo().Item2.TotalSeconds;
        }

        // PORTED_RVA: 0x51fe1d8
        public void CheckAndReset()
        {
            if (ViewDescription.DeliveryResetAvailableRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                GenerateContracts();
                ViewDescription.DeliveryResetReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                ContractsChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x52028c0
        public void NextEvent()
        {
            int nextIndex = CurrentEventIndex + 1;
            if (nextIndex == MaxProgress)
            {
                CallComplete();
                return;
            }
            CurrentEventIndex = nextIndex;
            _storage.SetProperty("current_event_index", CurrentEventIndex);
        }

        // PORTED_RVA: 0x520294c
        public bool CheckEvent()
        {
            DeliveryContractsEventViewDescription evt = _manager.References.DeliveryContractsView.Events[Events[CurrentEventIndex]];
            return _random.FromRange(0, 101) <= evt.Probability;
        }

        // PORTED_RVA: 0x5202a80
        public bool WasteLastStack()
        {
            IInventories inventories = _manager.Player.PlayerInventories.Get(ViewDescription.PlayerInventoryId);
            foreach (IInventory part in inventories.InventoryParts)
            {
                for (int i = part.Cells.Count - 1; i >= 0; i--)
                {
                    IInventoryCell cell = part.Cells[i];
                    if (!cell.IsEmpty())
                    {
                        cell.Clear();
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x51f78f8
        public void UpdateRewardItems()
        {
            IInventories inventories = _manager.Player.PlayerInventories.Get(ViewDescription.PlayerInventoryId);
            List<(string, int)> currentStacks = new List<(string, int)>(inventories.CellsCount());
            foreach (IInventory part in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        currentStacks.Add((cell.Stack.GetDescription().Id, cell.Stack.GetAmount()));
                    }
                    else
                    {
                        currentStacks.Add((string.Empty, 0));
                    }
                }
            }

            List<(int, string, int)> list1 = new List<(int, string, int)>();
            List<(int, string, int)> list2 = new List<(int, string, int)>();
            bool changed = false;
            for (int i = 0; i < RewardItems.Count; i++)
            {
                (int state, string stackId, int amount) = RewardItems[i];
                (string newStackId, int newAmount) = i <= currentStacks.Count - 1 ? currentStacks[i] : (string.Empty, 0);
                if (stackId != newStackId)
                {
                    if (!string.IsNullOrEmpty(stackId))
                    {
                        list2.Add((3, stackId, amount));
                    }
                    if (!string.IsNullOrEmpty(newStackId))
                    {
                        list1.Add((2, newStackId, newAmount));
                    }
                    changed = true;
                }
                else
                {
                    if (state == 3)
                    {
                        list2.Add((3, stackId, amount));
                        changed = true;
                    }
                    if (!string.IsNullOrEmpty(newStackId))
                    {
                        list1.Add((2, newStackId, newAmount));
                    }
                    changed |= newAmount != amount;
                }
            }

            if (!changed)
            {
                return;
            }

            RewardItems.Clear();
            foreach ((int, string, int) item in list1)
            {
                RewardItems.Add(item);
            }
            foreach ((int, string, int) item in list2)
            {
                RewardItems.Add(item);
            }
            while (RewardItems.Count < 3)
            {
                RewardItems.Add((0, string.Empty, 0));
            }
            SaveRewardItems();
        }

        // PORTED_RVA: 0x5202e84
        public void ShowCurrencyNotify()
        {
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup(ViewDescription.CurrencyNotifyDialogId);
            dialog.Show();
        }

        // PORTED_RVA: 0x52026b0
        private void GenerateContracts()
        {
            bool seasonInProgress = _manager.References.Requirements[ViewDescription.SeasonRequirementId].Requirement.Check(_manager.Player);
            Dictionary<int, List<DeliveryContractViewDescription>> availableSimple = CalculateAvailableContracts(_simpleContractsByDifficulties, out _simpleDifficulties);
            Dictionary<int, List<DeliveryContractViewDescription>> availableSeason = CalculateAvailableSeasonContracts(seasonInProgress);
            ExcludePreviousAndIncludeBoughtSeasonal(availableSimple, availableSeason, out List<DeliveryContractViewDescription> savedSeasonal);
            ActiveContracts.Clear();
            FillActiveContracts(availableSimple, availableSeason, savedSeasonal);
        }

        // PORTED_RVA: 0x5201a40
        private void GenerateEvents()
        {
            DeliveryContractViewDescription contract = ViewDescription.Contracts[CurrentContract];
            List<string> availableEvents = new List<string>();
            foreach (string eventId in contract.AdditionalEvents)
            {
                DeliveryContractsEventViewDescription evt = _manager.References.DeliveryContractsView.Events[eventId];
                if (_manager.References.Requirements[evt.RequirementId].Requirement.Check(_manager.Player))
                {
                    availableEvents.Add(eventId);
                }
            }
            foreach (string eventId in ViewDescription.EventGroups[contract.EventsGroup])
            {
                DeliveryContractsEventViewDescription evt = _manager.References.DeliveryContractsView.Events[eventId];
                if (_manager.References.Requirements[evt.RequirementId].Requirement.Check(_manager.Player))
                {
                    availableEvents.Add(eventId);
                }
            }

            List<string> selectedEvents = new List<string>(MaxProgress);
            int maxEvents = Math.Min(contract.Max[_random.FromRange(0, contract.Max.Count)], 7);
            for (int i = 0; i < maxEvents; i++)
            {
                string evtId = availableEvents[_random.FromRange(0, availableEvents.Count)];
                selectedEvents.Add(evtId);
                availableEvents.Remove(evtId);
            }
            for (int i = maxEvents; i < MaxProgress; i++)
            {
                selectedEvents.Add(string.Empty);
            }

            int count = selectedEvents.Count;
            Events = new List<string>(count);
            for (int i = 0; i < count; i++)
            {
                string evtId = selectedEvents[_random.FromRange(0, selectedEvents.Count)];
                Events.Add(evtId);
                selectedEvents.Remove(evtId);
            }
            _storage.SetProperty("events", Events);
            CurrentEventIndex = 0;
            _storage.SetProperty("current_event_index", 0);
        }

        // PORTED_RVA: 0x51ff680
        private void CacheAllContractsBySeasonAndDifficulty()
        {
            _seasonContractsByDifficulties.Clear();
            foreach (DeliveryContractViewDescription contract in ViewDescription.Contracts.Values)
            {
                Dictionary<int, List<DeliveryContractViewDescription>> target = contract.Seasonal
                    ? _seasonContractsByDifficulties
                    : _simpleContractsByDifficulties;
                CacheContractByDifficulty(contract, ref target);
            }
        }

        // PORTED_RVA: 0x5204110
        private static void CacheContractByDifficulty(DeliveryContractViewDescription contract, ref Dictionary<int, List<DeliveryContractViewDescription>> contractsByDifficulty)
        {
            if (!contractsByDifficulty.TryGetValue(contract.Difficulty, out List<DeliveryContractViewDescription> list))
            {
                list = new List<DeliveryContractViewDescription>();
                contractsByDifficulty.Add(contract.Difficulty, list);
            }
            list.Add(contract);
        }

        // PORTED_RVA: 0x5202f30
        private Dictionary<int, List<DeliveryContractViewDescription>> CalculateAvailableContracts(Dictionary<int, List<DeliveryContractViewDescription>> simpleContractsByDifficulties, out List<int> difficulties)
        {
            HashSet<int> difficultiesSet = new HashSet<int>();
            Dictionary<int, List<DeliveryContractViewDescription>> result = new Dictionary<int, List<DeliveryContractViewDescription>>();
            foreach (KeyValuePair<int, List<DeliveryContractViewDescription>> pair in simpleContractsByDifficulties)
            {
                result.Add(pair.Key, new List<DeliveryContractViewDescription>());
                foreach (DeliveryContractViewDescription contract in pair.Value)
                {
                    if (_manager.References.Requirements[contract.AvailableRequirementId].Requirement.Check(_manager.Player))
                    {
                        difficultiesSet.Add(pair.Key);
                        result[pair.Key].Add(contract);
                    }
                }
            }
            difficulties = new List<int>(difficultiesSet);
            return result;
        }

        // PORTED_RVA: 0x52035c4
        private Dictionary<int, List<DeliveryContractViewDescription>> CalculateAvailableSeasonContracts(bool seasonInProgress)
        {
            if (!seasonInProgress)
            {
                return new Dictionary<int, List<DeliveryContractViewDescription>>();
            }
            return CalculateAvailableContracts(_seasonContractsByDifficulties, out _);
        }

        // PORTED_RVA: 0x520365c
        private void ExcludePreviousAndIncludeBoughtSeasonal(Dictionary<int, List<DeliveryContractViewDescription>> simpleContracts, Dictionary<int, List<DeliveryContractViewDescription>> seasonalContracts, out List<DeliveryContractViewDescription> savedSeasonal)
        {
            savedSeasonal = new List<DeliveryContractViewDescription>(2);
            foreach (string contractId in ActiveContracts)
            {
                DeliveryContractViewDescription contract = ViewDescription.Contracts[contractId];
                if (contract.Seasonal)
                {
                    IRequirement _ = _manager.References.Requirements[contract.IsNotUsedRequirementId].Requirement;
                    if (seasonalContracts.ContainsKey(contract.Difficulty))
                    {
                        seasonalContracts[contract.Difficulty].Remove(contract);
                    }
                }
                else if (ViewDescription.RandomizeContracts)
                {
                    if (simpleContracts.ContainsKey(contract.Difficulty))
                    {
                        simpleContracts[contract.Difficulty].Remove(contract);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5203a44
        private void FillActiveContracts(Dictionary<int, List<DeliveryContractViewDescription>> availableSimpleContracts, Dictionary<int, List<DeliveryContractViewDescription>> availableSeasonContracts, List<DeliveryContractViewDescription> savedSeasonal)
        {
            List<DeliveryContractViewDescription> allSeasonal = new List<DeliveryContractViewDescription>();
            foreach (List<DeliveryContractViewDescription> list in availableSeasonContracts.Values)
            {
                allSeasonal.AddRange(list);
            }

            int cycle = ViewDescription.SeasonalContractPositionCycle;
            int rows = (int)((float)ViewDescription.ContractsQuantity / (float)cycle);
            int addedCount = 0;
            int difficultyIndex = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cycle; col++)
                {
                    if (addedCount >= ViewDescription.ContractsQuantity)
                    {
                        break;
                    }
                    if (col == cycle - 1)
                    {
                        if (savedSeasonal.Count > 0)
                        {
                            DeliveryContractViewDescription chosen = savedSeasonal[0];
                            savedSeasonal.Remove(chosen);
                            ActiveContracts.Add(chosen.Id);
                            addedCount++;
                            continue;
                        }
                        if (allSeasonal.Count > 0)
                        {
                            DeliveryContractViewDescription chosen = allSeasonal[_random.FromRange(0, allSeasonal.Count)];
                            allSeasonal.Remove(chosen);
                            ActiveContracts.Add(chosen.Id);
                            addedCount++;
                            continue;
                        }
                    }

                    int idx = difficultyIndex <= _simpleDifficulties.Count - 1 ? difficultyIndex : 0;
                    List<DeliveryContractViewDescription> list = availableSimpleContracts[_simpleDifficulties[idx]];
                    for (int offset = 0; offset < _simpleDifficulties.Count; offset++)
                    {
                        int wrapped = idx + offset >= _simpleDifficulties.Count
                            ? idx + offset - _simpleDifficulties.Count
                            : idx + offset;
                        list = availableSimpleContracts[_simpleDifficulties[wrapped]];
                        if (list.Count > 0)
                        {
                            break;
                        }
                    }

                    if (list.Count > 0)
                    {
                        DeliveryContractViewDescription chosen = ViewDescription.RandomizeContracts
                            ? list[_random.FromRange(0, list.Count)]
                            : list.FirstOrDefault();
                        list.Remove(chosen);
                        ActiveContracts.Add(chosen.Id);
                        addedCount++;
                    }

                    difficultyIndex = idx + 1;
                }
            }

            _storage.SetProperty("contracts", ActiveContracts);
        }
    }
}
