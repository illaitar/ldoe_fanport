// PORTED_CLASS: Client.Game.Dialogs.Market.MarketDialogController
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog;
using Assets.Core.Game.Dialogs.Seasons.BattlePass;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Ecs.Resource;
using I2.Loc;
using UnityEngine;
using UnityEngine.Pool;
using Utils;

namespace Client.Game.Dialogs.Market
{
    public sealed class MarketDialogController : DialogController
    {
        public MarketDialogContainer Container;
        private const string AnalyticsAction = "black_market";
        private const string ShowDialogAnalyticsLabel = "open";
        private MarketStorage _storage;
        private MarketDialogDescription _description;
        private MarketRewardCell _selectedItem;
        private IResource _syncCurrencyResource;
        private bool _isBuying;

        // PORTED_RVA: 0x512b2a8
        public override string DialogId => MarketStorage.ModelId;

        // PORTED_RVA: 0x512b300
        private long LastResetTs => _storage.LastResetTs;

        // PORTED_RVA: 0x512b2e8
        protected override GameObject GetRoot() => Container.Root;

        // PORTED_RVA: 0x512b380
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x512b384
        protected override void OnShow()
        {
            string contentViewId = GetDialogParam<string>("content_view");
            IDictionary<string, object> paramsNode = Manager.References.ContentViews[contentViewId].ParamsNode;
            _description = FactoryManager.Factory.Build<MarketDialogDescription>(
                paramsNode.GetString("type", string.Empty),
                contentViewId,
                paramsNode);

            InitStorageModel();
            InitView();
            ResetAssortmentIfTimerExpired();
            LoadAssortment();
            SelectFirstAvailableItem();
            Container.Root.SetActive(true);
            ShowDialogAnalytics();
            Attach();
        }

        // PORTED_RVA: 0x512bc38
        private void ShowDialogAnalytics()
        {
            if (string.IsNullOrEmpty(_description.AnalyticsCategory))
            {
                return;
            }

            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_3", BattlePassHelper.GetAnalyticsAdjustedCurrentSeasonLabel(Manager) }
            };
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _description.AnalyticsCategory,
                AnalyticsAction,
                ShowDialogAnalyticsLabel,
                1,
                _description.Id,
                fields);
        }

        // PORTED_RVA: 0x512c3f8
        private void SendBuyItemAnalytics(SingleRewardInfo singleRewardInfo, double price)
        {
            if (string.IsNullOrEmpty(_description.AnalyticsCategory))
            {
                return;
            }

            Dictionary<string, object> fields = new Dictionary<string, object>
            {
                { "sublabel_2", (int)singleRewardInfo.Amount },
                { "sublabel_3", BattlePassHelper.GetAnalyticsAdjustedCurrentSeasonLabel(Manager) }
            };
            Manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _description.AnalyticsCategory,
                AnalyticsAction,
                _description.AnalyticsBuyLabel,
                (int)price,
                singleRewardInfo.Id,
                fields);
        }

        // PORTED_RVA: 0x512b724
        private void InitView()
        {
            Container.TitleLabel.text = LocalizationManager.GetTermTranslation(_description.TitleTerm);
            Container.TimerDescriptionLabel.text = LocalizationManager.GetTermTranslation(_description.TimerDescriptionTerm);

            if (_description is SyncMarketDialogDescription syncDesc)
            {
                Container.CurrencyResourceView.InitSync(Manager, syncDesc.CurrencyResource);
            }
            else
            {
                LocalMarketDialogDescription localDesc = (LocalMarketDialogDescription)_description;
                Container.CurrencyResourceView.Init(Manager, localDesc.CurrencyResource);
            }

            Container.CurrencyResourceView.Update();
            UpdateTimerView();
            InitPoolsLockView();
        }

        // PORTED_RVA: 0x512c738
        private void InitPoolsLockView()
        {
            for (int i = 0; i < Container.ItemsPoolView.Length; i++)
            {
                MarketItemsPoolView poolView = Container.ItemsPoolView[i];
                ItemsPoolDescription poolDesc = _description.Pools[i];
                bool available = poolDesc.UnlockRequirement.Check(Manager.Player);
                poolView.SetAvailable(available);
                string caption = string.IsNullOrEmpty(poolDesc.LockedCaption)
                    ? _description.LevelLabelCaption
                    : poolDesc.LockedCaption;
                poolView.SetLevel(poolDesc.VipLevel, LocalizationManager.GetTermTranslation(caption));
            }
        }

        // PORTED_RVA: 0x512b5ec
        private void InitStorageModel()
        {
            _storage = new MarketStorage(Manager.Player, _description.Id);
            bool hasEmptyPool = false;
            for (int i = 0; i < _description.Pools.Count; i++)
            {
                List<int> items = _storage.GetItems(i.ToString());
                hasEmptyPool |= items.Count == 0;
            }

            if (hasEmptyPool)
            {
                InitStorageItemsPool();
            }
            else
            {
                RegenerateStalePools();
            }
        }

        // PORTED_RVA: 0x512cc0c
        private void RegenerateStalePools()
        {
            for (int i = 0; i < _description.Pools.Count; i++)
            {
                string poolId = i.ToString();
                List<int> items = _storage.GetItems(poolId);
                if (!AreIndicesInPool(items, _description.Pools[i].Items.Count) ||
                    _storage.GetStates(poolId).Count < items.Count)
                {
                    InitStoragePoolItems(i);
                }
            }

            // PORTED_RVA: 0x512cd48
            static bool AreIndicesInPool(List<int> indices, int itemsCount)
            {
                foreach (int index in indices)
                {
                    if (index < 0 || index >= itemsCount)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        // PORTED_RVA: 0x512ba70
        private void LoadAssortment()
        {
            for (int i = 0; i < Container.ItemsPoolView.Length; i++)
            {
                string poolId = string.Format("{0}", i);
                InitItems(poolId, Container.ItemsPoolView[i], _description.Pools[i]);
            }
        }

        // PORTED_RVA: 0x512d308
        private void InitItems(string poolId, MarketItemsPoolView view, ItemsPoolDescription description)
        {
            List<int> items = _storage.GetItems(poolId);
            List<int> states = _storage.GetStates(poolId);
            for (int i = 0; i < view.Items.Length; i++)
            {
                MarketRewardCell cell = view.Items[i];
                cell.Dispose();
                int itemIndex = items[i];
                ItemDescription itemDescription = description.Items[itemIndex];
                SingleRewardInfo rewardInfo = itemDescription.GetRewardInfo(Manager);

                MarketRewardCell.State state;
                if (IsLockedState(description))
                {
                    state = MarketRewardCell.State.Locked;
                }
                else if (IsSoldState(itemDescription))
                {
                    state = MarketRewardCell.State.Sold;
                }
                else
                {
                    state = (MarketRewardCell.State)states[i];
                }

                cell.Init(Manager, rewardInfo);
                cell.SetUserData(new MarketRewardCell.Data((poolId, itemIndex), itemDescription.GetPrice(Manager), itemDescription.ShowCountGradient));
                cell.SetOrdinalIndex(i);
                cell.SetState(state);
                cell.Draw();
            }
        }

        // PORTED_RVA: 0x512d568
        private bool IsLockedState(ItemsPoolDescription description)
        {
            return !description.UnlockRequirement.Check(Manager.Player);
        }

        // PORTED_RVA: 0x512d638
        private bool IsSoldState(ItemDescription itemDescription)
        {
            if (CheckUniqueItemExceed(itemDescription.GetTrackingId(Manager)))
            {
                return true;
            }

            return !itemDescription.AvailableRequirement.Check(Manager.Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x512bb94
        private void SelectFirstAvailableItem()
        {
            MarketRewardCell firstAvailable = null;
            foreach (MarketItemsPoolView poolView in Container.ItemsPoolView)
            {
                foreach (MarketRewardCell cell in poolView.Items)
                {
                    if (cell.IsSelectable)
                    {
                        firstAvailable = cell;
                        goto Found;
                    }
                }
            }

        Found:
            SelectNewItem(firstAvailable);
        }

        // PORTED_RVA: 0x512bd74
        private void Attach()
        {
            Container.CloseButton.onClick.AddListener(OnCancelClick);
            Container.BuyButton.onClick.AddListener(BuyItem);
            Manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;

            if (_description is SyncMarketDialogDescription syncDesc)
            {
                _syncCurrencyResource = Manager.Player.Context.SyncModels.UserModel.Resources[syncDesc.CurrencyResource];
                _syncCurrencyResource.AmountChanged += OnSyncCurrencyChanged;
                Manager.Player.ServerCommandModel.OnExecuted += OnServerCommandExecuted;
            }
            else if (_description is LocalMarketDialogDescription localDesc)
            {
                localDesc.CurrencyResource.AttachOnChangeResource(Manager.Player, OnResourceChanged);
            }

            foreach (MarketItemsPoolView poolView in Container.ItemsPoolView)
            {
                foreach (MarketRewardCell cell in poolView.Items)
                {
                    cell.Clicked += OnItemClicked;
                }
            }
        }

        // PORTED_RVA: 0x512db78
        private void Detach()
        {
            Container.CloseButton.onClick.RemoveListener(OnCancelClick);
            Container.BuyButton.onClick.RemoveListener(BuyItem);
            Container.CurrencyResourceView.Dispose();
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;

            if (_syncCurrencyResource != null)
            {
                _syncCurrencyResource.AmountChanged -= OnSyncCurrencyChanged;
                _syncCurrencyResource = null;
                Manager.Player.ServerCommandModel.OnExecuted -= OnServerCommandExecuted;
            }
            else if (_description is LocalMarketDialogDescription localDesc)
            {
                localDesc.CurrencyResource.DetachOnChangeResource(Manager.Player, OnResourceChanged);
            }

            foreach (MarketItemsPoolView poolView in Container.ItemsPoolView)
            {
                foreach (MarketRewardCell cell in poolView.Items)
                {
                    cell.Clicked -= OnItemClicked;
                }
            }
        }

        // PORTED_RVA: 0x512e11c
        private void OnResourceChanged()
        {
            UpdateBuyButton();
        }

        // PORTED_RVA: 0x512e32c
        private void OnSyncCurrencyChanged(IResource resource, long oldAmount, long newAmount)
        {
            UpdateBuyButton();
        }

        // PORTED_RVA: 0x512e330
        private void OnServerCommandExecuted()
        {
            if (!(Manager.Player.ServerCommandModel.ClientCommand is MarketSyncClientCommand command) ||
                command.MarketId != _description.Id)
            {
                return;
            }

            MarketRewardCell selected = _selectedItem;
            LoadAssortment();
            if (selected != null && selected.IsSelectable)
            {
                SelectNewItem(selected);
            }
            else
            {
                SelectFirstAvailableItem();
            }
        }

        // PORTED_RVA: 0x512e4a8
        private void OnSecondsRateTick()
        {
            UpdateTimerView();
            ResetAssortmentIfTimerExpired();
        }

        // PORTED_RVA: 0x512c5a8
        private void UpdateTimerView()
        {
            TimeSpan remaining = _description.TimerMode.GetRemainingTime(Manager.Player, LastResetTs);
            Container.TimeLabel.text = TextHelper.ParsTime(remaining.TotalSeconds);
        }

        // PORTED_RVA: 0x512b8e4
        private void ResetAssortmentIfTimerExpired()
        {
            if (_description.TimerMode.IsExpired(Manager.Player, LastResetTs) && _description.TimerMode.Renewable)
            {
                UpdateAssortment();
                LoadAssortment();
                SelectFirstAvailableItem();
                UpdateTimerView();
            }
        }

        // PORTED_RVA: 0x512e4c0
        private void UpdateAssortment()
        {
            SetLastResetTs();
            InitStorageItemsPool();
        }

        // PORTED_RVA: 0x512e4d8
        private void SetLastResetTs()
        {
            _storage.LastResetTs = (long)Manager.TsNow.Now;
        }

        // PORTED_RVA: 0x512cb98
        private void InitStorageItemsPool()
        {
            for (int i = 0; i < _description.Pools.Count; i++)
            {
                InitStoragePoolItems(i);
            }
        }

        // PORTED_RVA: 0x512cee4
        private void InitStoragePoolItems(int poolIndex)
        {
            int slotsCount = Container.ItemsPoolView[poolIndex].Items.Length;
            ItemsPoolDescription poolDescription = _description.Pools[poolIndex];
            using (HashSetPool<string>.Get(out HashSet<string> exceededItems))
            {
                foreach (ItemDescription item in poolDescription.Items)
                {
                    string trackingId = item.GetTrackingId(Manager);
                    if (CheckUniqueItemExceed(trackingId))
                    {
                        exceededItems.Add(trackingId);
                    }
                }

                int[] indices = _description.ItemSequencer
                    .GetIndicesSequence(Manager, slotsCount, poolDescription.Items, exceededItems)
                    .ToArray();
                _storage.SetPoolItems(string.Format("{0}", poolIndex), indices);
            }
        }

        // PORTED_RVA: 0x512e8dc
        private async void BuyItem()
        {
            if (_selectedItem == null || _isBuying)
            {
                return;
            }

            double price = _selectedItem.UserData.Price;
            if ((int)Container.CurrencyResourceView.Amount < price)
            {
                return;
            }

            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            Player player = Manager.Player;
            MarketRewardCell selectedItem = _selectedItem;
            SingleRewardInfo rewardInfo = selectedItem.RewardInfo;

            if (!await CurrencyLimitChecker.CheckByRewardInfoAsync(player, rewardInfo, false, true, null))
            {
                return;
            }

            (string poolId, int itemIndex) = selectedItem.UserData.PoolPosition;
            int.TryParse(poolId, out int poolIndex);
            ItemDescription marketItemDescription = _description.Pools[poolIndex].Items[itemIndex];

            if (!IsBuyRewardCanBeTaken(marketItemDescription))
            {
                ShowFullInventoryNotification();
                return;
            }

            if (marketItemDescription is SyncItemDescription syncItemDescription)
            {
                await BuySyncItem(selectedItem, poolId, syncItemDescription, rewardInfo, price);
                return;
            }

            Assets.Core.Models.Resources.IResource currencyResource =
                ((LocalMarketDialogDescription)_description).CurrencyResource.GetResource(player, out _);
            _isBuying = true;
            UpdateBuyButton();
            string trackingId = marketItemDescription.GetTrackingId(Manager);
            MarkItemSold(selectedItem, poolId);
            await marketItemDescription.BuyReward.AwardAsync(player);
            SetUniqueItem(trackingId);
            currencyResource.AddAmount(-price);
            currencyResource.AcceptAddedAmount();
            _isBuying = false;
            FinishBuy(selectedItem, marketItemDescription, rewardInfo, price);
        }

        // PORTED_RVA: 0x512e988
        private bool IsBuyRewardCanBeTaken(ItemDescription marketItemDescription)
        {
            Player player = Manager.Player;
            IInventories inventories = player.Character.Inventories;
            return InventoriesHelper.GetDesireFreeCellsForReward(player, inventories, marketItemDescription.BuyReward, 1, true, true) <= inventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x512ea98
        private async IAwaiter<bool> BuySyncItem(
            MarketRewardCell selectedItem,
            string poolId,
            SyncItemDescription marketItemDescription,
            SingleRewardInfo rewardInfo,
            double price)
        {
            if (marketItemDescription.TryGetPriceAction(Manager, out ISyncPriceAction priceAction) &&
                Manager.Player.ServerCommandModel.IsEmpty)
            {
                _isBuying = true;
                UpdateBuyButton();
                int.TryParse(poolId, out int poolIndex);
                bool succeeded = false;
                MarketSyncClientCommand command = new MarketSyncClientCommand(
                    _description.Id,
                    poolIndex,
                    selectedItem.OrdinalIndex,
                    selectedItem.UserData.PoolPosition.Item2,
                    marketItemDescription.GetTrackingId(Manager),
                    LastResetTs,
                    AnalyticsAction,
                    Manager.Player,
                    priceAction,
                    () => succeeded = true,
                    () => { },
                    priceAction.ItemAnalytics);

                (_, _) = await Manager.Player.ServerCommandModel.AddAction(command);
                _isBuying = false;
                if (succeeded)
                {
                    FinishBuy(selectedItem, marketItemDescription, rewardInfo, price);
                }
                else
                {
                    UpdateBuyButton();
                }

                return succeeded;
            }

            return false;
        }

        // PORTED_RVA: 0x512ebd8
        private void MarkItemSold(MarketRewardCell item, string poolId)
        {
            _storage.SetSlotState(poolId, item.OrdinalIndex, MarketRewardCell.State.Sold);
        }

        // PORTED_RVA: 0x512ed30
        private void FinishBuy(
            MarketRewardCell item,
            ItemDescription marketItemDescription,
            SingleRewardInfo rewardInfo,
            double price)
        {
            if (!string.IsNullOrEmpty(marketItemDescription.BuyGameEvent))
            {
                Manager.GameEventsManager.TriggerEvent(marketItemDescription.BuyGameEvent);
            }

            SendBuyItemAnalytics(rewardInfo, price);
            Manager.Player.Companions.Analytics.GetStripes(rewardInfo.Id, _description.Id, rewardInfo.Amount);
            item.SetState(MarketRewardCell.State.Sold);
            item.Select(false);
            SelectFirstAvailableItem();
            UpdateBuyButton();
        }

        // PORTED_RVA: 0x512ee58
        private void ShowFullInventoryNotification()
        {
            Container.FullInventoryNotify.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full"));
        }

        // PORTED_RVA: 0x512e120
        private void UpdateBuyButton()
        {
            bool hasSelected = _selectedItem != null;
            Container.BuyButtonResourceImage.gameObject.SetSafeActive(hasSelected);
            if (hasSelected)
            {
                double price = _selectedItem.UserData.Price;
                Container.BuyButton.interactable = price <= (int)Container.CurrencyResourceView.Amount && !_isBuying;
                Container.BuyButtonAmountLabel.text = string.Format("{0}", price);
                Container.BuyButtonResourceImage.sprite = Manager.LoadManager.GetSprite(GetCurrencyIconSmall());
            }
            else
            {
                Container.BuyButton.interactable = false;
                Container.BuyButtonAmountLabel.text = string.Empty;
            }
        }

        // PORTED_RVA: 0x512ef0c
        private string GetCurrencyIconSmall()
        {
            if (_description is SyncMarketDialogDescription syncDesc)
            {
                return Manager.References.ServerResourceViewDescriptions[syncDesc.CurrencyResource].IconSmall;
            }

            ((LocalMarketDialogDescription)_description).CurrencyResource.GetResource(Manager.Player, out ResourceViewDescription resourceView);
            return resourceView.IconSmall;
        }

        // PORTED_RVA: 0x512f070
        private void SetUniqueItem(string itemId)
        {
            if (_description.UniqueItemsLimits.ContainsKey(itemId))
            {
                _storage.IncrementBoughtCount(itemId);
            }
        }

        // PORTED_RVA: 0x512d870
        private bool CheckUniqueItemExceed(string itemId)
        {
            if (!_description.UniqueItemsLimits.ContainsKey(itemId))
            {
                return false;
            }

            return _storage.GetBoughtCount(itemId) >= _description.UniqueItemsLimits[itemId];
        }

        // PORTED_RVA: 0x512f268
        protected override void OnHide()
        {
            Manager.ModelView.TooltipModelView.HideTooltip();
            Detach();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x512f2bc
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x512f2c0
        private void OnCancelClick()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x512f32c
        private void OnItemClicked(MarketRewardCell item)
        {
            if (!item.IsSelectable)
            {
                return;
            }

            SelectNewItem(item);
        }

        // PORTED_RVA: 0x512d9e0
        private void SelectNewItem(MarketRewardCell item)
        {
            if (_selectedItem != null)
            {
                _selectedItem.Select(false);
            }

            if (item != null)
            {
                item.Select(true);
            }

            _selectedItem = item;
            UpdateBuyButton();
        }

        // PORTED_RVA: 0x512f34c
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x512f350
        public MarketDialogController()
        {
        }
    }
}
