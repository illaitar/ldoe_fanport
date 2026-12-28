// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.SortedInboxItemsViewCollection
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Sync;
using LdoeClient.Models.FreeInventoryItems;
using LdoeClient.Models.Gacha;
using LdoeClient.Models.Inbox;
using LdoeClient.Models.RewardsBoxes;
using Models.Model.CumulativePackItem;
using Models.Model.CumulativePacks;
using Models.Model.InboxItems;

namespace Assets.Core.Game.Shop.Controllers
{
    public class SortedInboxItemsViewCollection : Collection<IInboxItemControllerDataProvider>, IDisposable
    {
        private readonly GameManager _manager;
        private readonly IShopInbox _inbox;
        private readonly BoolFlag _syncAvailableFlag;
        private readonly IInboxModel _syncInbox;
        private readonly IGachasModel _syncGachas;
        private readonly ICumulativePacks _syncCumulativePacks;
        private readonly IFreeInventoryItemsModel _syncFreeInventoryItems;
        private readonly IRewardsBoxesModel _syncRewardsBoxes;
        private readonly IDictionary<IShopInboxItem, IInboxItemControllerDataProvider> _shopItemDataProviders = new Dictionary<IShopInboxItem, IInboxItemControllerDataProvider>();
        private readonly IDictionary<string, IInboxItemControllerDataProvider> _syncItemDataProviders = new Dictionary<string, IInboxItemControllerDataProvider>();
        private readonly IDictionary<string, IInboxItemControllerDataProvider> _syncGachaItemDataProviders = new Dictionary<string, IInboxItemControllerDataProvider>();
        private readonly IDictionary<string, IInboxItemControllerDataProvider> _syncCumulativePackItemDataProviders = new Dictionary<string, IInboxItemControllerDataProvider>();
        private readonly IDictionary<string, IInboxItemControllerDataProvider> _syncFreeItemDataProviders = new Dictionary<string, IInboxItemControllerDataProvider>();
        private readonly IDictionary<string, IInboxItemControllerDataProvider> _syncRewardsBoxesDataProviders = new Dictionary<string, IInboxItemControllerDataProvider>();
        private readonly List<KeyValuePair<int, IInboxItemControllerDataProvider>> _topItems = new List<KeyValuePair<int, IInboxItemControllerDataProvider>>();
        private readonly HashSet<object> _newSyncItems = new HashSet<object>();

        // PORTED_RVA: 0x49385fc
        // PORTED_RVA: 0x49386ac
        public event Action<SortedInboxItemsViewCollection> Changed;

        // PORTED_RVA: 0x493875c
        public SortedInboxItemsViewCollection(GameManager manager)
        {
            _manager = manager;
            _inbox = manager.Player.ShopInbox;
            _syncAvailableFlag = _manager.Player.BoolFlags["sync_available"];
            _syncInbox = manager.SyncGameManager.Models.UserModel.Inbox;
            _syncGachas = manager.SyncGameManager.Models.UserModel.GachasModel;
            _syncCumulativePacks = manager.SyncGameManager.Models.UserModel.CumulativePackModel.BoughtPacks;
            _syncFreeInventoryItems = manager.SyncGameManager.Models.FreeInventoryItems;
            _syncRewardsBoxes = manager.SyncGameManager.Models.UserModel.RewardsBoxesModel;
            FillAndSortInboxItems();
            Attach();
        }

        // PORTED_RVA: 0x4939ad8
        public bool HaveNewSingleItems()
        {
            return _inbox.Items.Any(inboxItem => inboxItem.IsNew);
        }

        // PORTED_RVA: 0x4939c58
        public bool HaveNewSyncItems()
        {
            return _newSyncItems.Count > 0;
        }

        // PORTED_RVA: 0x4939ca8
        public void SetAllItemsViewed()
        {
            foreach (IShopInboxItem item in _inbox.Items)
            {
                item.SetViewed();
            }

            _newSyncItems.Clear();
        }

        // PORTED_RVA: 0x4938e98
        private void FillAndSortInboxItems()
        {
            ClearItems();
            List<IInboxItemControllerDataProvider> items = new List<IInboxItemControllerDataProvider>();
            FillClientInboxItems(items);
            if (_syncAvailableFlag.IsActive)
            {
                FillSyncInboxItems(items);
                FillSyncGachas(items);
                FillSyncCumulativePacks(items);
                FillSyncFreeItems(items);
                FillSyncRewardsBoxes(items);
            }

            items.Sort(SortItemsComparer);
            foreach (IInboxItemControllerDataProvider item in items)
            {
                AddItem(item);
            }
        }

        // PORTED_RVA: 0x4939ee8
        private void FillClientInboxItems(List<IInboxItemControllerDataProvider> items)
        {
            for (int i = 0; i < _inbox.Items.Count; i++)
            {
                IShopInboxItem item = _inbox.Items[i];
                InboxItemControllerDataProvider provider = new InboxItemControllerDataProvider(item, _manager.References);
                items.Add(provider);
                _shopItemDataProviders.Add(item, provider);
            }
        }

        // PORTED_RVA: 0x493a1ac
        private void FillSyncInboxItems(List<IInboxItemControllerDataProvider> items)
        {
            foreach (IInboxItem item in _syncInbox.Items)
            {
                SyncInboxItemControllerDataProvider provider = new SyncInboxItemControllerDataProvider(item, _syncInbox.Description.ItemLifetime, _newSyncItems);
                items.Add(provider);
                _syncItemDataProviders.Add(item.Id, provider);
            }
        }

        // PORTED_RVA: 0x493a638
        private void FillSyncGachas(List<IInboxItemControllerDataProvider> items)
        {
            foreach (IGachaModel gacha in _syncGachas)
            {
                SyncGachaViewDescription viewDescription = _manager.References.SyncGachaViewDescriptions[gacha.Id];
                if (!viewDescription.HideInbox)
                {
                    SyncGachaInboxItemControllerDataProvider provider = new SyncGachaInboxItemControllerDataProvider(gacha, viewDescription, _newSyncItems);
                    items.Add(provider);
                    _syncGachaItemDataProviders.Add(gacha.Id, provider);
                }
            }
        }

        // PORTED_RVA: 0x493ab90
        private void FillSyncCumulativePacks(List<IInboxItemControllerDataProvider> items)
        {
            foreach (string key in _syncCumulativePacks.Keys)
            {
                ICumulativePackItem pack = _syncCumulativePacks[key];
                SyncCumulativePackViewDescription viewDescription = _manager.References.SyncCumulativePackViewDescriptions[pack.Description.Id];
                SyncCumulativePackInboxItemControllerDataProvider provider = new SyncCumulativePackInboxItemControllerDataProvider(pack, viewDescription, _newSyncItems);
                items.Add(provider);
                _syncCumulativePackItemDataProviders.Add(key, provider);
            }
        }

        // PORTED_RVA: 0x493b1e0
        private void FillSyncFreeItems(List<IInboxItemControllerDataProvider> items)
        {
            foreach (IFreeInventoryItemModel item in _syncFreeInventoryItems)
            {
                SyncFreeInboxItemControllerDataProvider provider = new SyncFreeInboxItemControllerDataProvider(item, _newSyncItems);
                items.Add(provider);
                _syncFreeItemDataProviders.Add(item.Description.Id, provider);
            }
        }

        // PORTED_RVA: 0x493b6d8
        private void FillSyncRewardsBoxes(List<IInboxItemControllerDataProvider> items)
        {
            foreach (IRewardsBoxModel model in _syncRewardsBoxes)
            {
                SyncRewardsBoxesViewDescription viewDescription = _manager.References.SyncRewardsBoxesViewDescriptions[model.Id];
                SyncRewardsBoxesControllerDataProvider provider = new SyncRewardsBoxesControllerDataProvider(model, viewDescription, _newSyncItems);
                items.Add(provider);
                _syncRewardsBoxesDataProviders.Add(model.Description.Id, provider);
            }
        }

        // PORTED_RVA: 0x493bdd8
        private int SortItemsComparer(IInboxItemControllerDataProvider x, IInboxItemControllerDataProvider y)
        {
            if (x.IsExpirable(_manager))
            {
                if (!y.IsExpirable(_manager))
                {
                    return 1;
                }

                if (y.IsExpirable(_manager))
                {
                    return (int)(y.ExpiringTs(_manager) - x.ExpiringTs(_manager));
                }
            }
            else if (y.IsExpirable(_manager))
            {
                return -1;
            }

            if (x.IsOnTop)
            {
                if (!y.IsOnTop)
                {
                    return 1;
                }
            }
            else if (y.IsOnTop)
            {
                return -1;
            }

            return (int)(x.StartTs - y.StartTs);
        }

        // PORTED_RVA: 0x493c3b8
        private void AddInboxItem(IShopInboxItem inboxItem)
        {
            InboxItemControllerDataProvider provider = new InboxItemControllerDataProvider(inboxItem, _manager.References);
            _shopItemDataProviders.Add(inboxItem, provider);
            AddItem(provider);
        }

        // PORTED_RVA: 0x493bc98
        private void AddItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            if (itemDataProvider.IsOnTop && !(itemDataProvider is InboxItemControllerDataProvider))
            {
                InsertToTopItems(itemDataProvider);
            }
            else
            {
                Insert(_topItems.Count, itemDataProvider);
            }

            AttachItem(itemDataProvider);
        }

        // PORTED_RVA: 0x493c4c4
        private void InsertToTopItems(IInboxItemControllerDataProvider itemDataProvider)
        {
            int index = 0;
            foreach (KeyValuePair<int, IInboxItemControllerDataProvider> pair in _topItems)
            {
                if (itemDataProvider.TopPriority <= pair.Key)
                {
                    break;
                }

                index++;
            }

            _topItems.Insert(index, new KeyValuePair<int, IInboxItemControllerDataProvider>(itemDataProvider.TopPriority, itemDataProvider));
            Insert(index, itemDataProvider);
        }

        // PORTED_RVA: 0x493c854
        private void AttachItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            itemDataProvider.AmountChanged += OnInboxItemChanged;
            itemDataProvider.Attach();
        }

        // PORTED_RVA: 0x493c9a0
        private void DetachItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            itemDataProvider.AmountChanged -= OnInboxItemChanged;
            itemDataProvider.Detach();
        }

        // PORTED_RVA: 0x493caf0
        private void OnInboxItemChanged(IInboxItemControllerDataProvider itemDataProvider, int oldValue, int newValue)
        {
            if (oldValue < newValue && !itemDataProvider.IsOnTop)
            {
                Remove(itemDataProvider);
                Insert(_topItems.Count, itemDataProvider);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x49390dc
        private void Attach()
        {
            _inbox.ItemAdded += OnItemAdded;
            _inbox.ItemRemoved += OnItemRemoved;
            _inbox.ItemChanged += OnCollectionChanged;
            _syncAvailableFlag.Changed += OnSyncAvailableChanged;
            _syncInbox.OnItemAdded += OnSyncItemAdded;
            _syncInbox.OnItemRemoved += OnSyncItemRemoved;
            _syncInbox.OnInboxRebuilt += OnSyncInboxRebuilt;
            _syncGachas.Added += OnSyncGachaAdded;
            _syncGachas.Removed += OnSyncGachaRemoved;
            _syncCumulativePacks.ItemAdded += OnSyncCumulativePackItemAdded;
            _syncCumulativePacks.ItemRemoved += OnSyncCumulativePackItemRemoved;
            _syncFreeInventoryItems.Added += OnSyncFreeItemAdded;
            _syncFreeInventoryItems.Removed += OnSyncFreeItemRemoved;
            _syncRewardsBoxes.Added += OnSyncRewardsBoxesAdded;
            _syncRewardsBoxes.Removed += OnSyncRewardsBoxesRemoved;
        }

        // PORTED_RVA: 0x493cc5c
        private void AddToNewSyncItems(object item)
        {
            _newSyncItems.Add(item);
        }

        // PORTED_RVA: 0x493ccb4
        private void RemoveFromNewSyncItems(object item)
        {
            _newSyncItems.Remove(item);
        }

        // PORTED_RVA: 0x493cd0c
        private void Detach()
        {
            _inbox.ItemAdded -= OnItemAdded;
            _inbox.ItemRemoved -= OnItemRemoved;
            _inbox.ItemChanged -= OnCollectionChanged;
            _syncAvailableFlag.Changed -= OnSyncAvailableChanged;
            _syncInbox.OnItemAdded -= OnSyncItemAdded;
            _syncInbox.OnItemRemoved -= OnSyncItemRemoved;
            _syncInbox.OnInboxRebuilt -= OnSyncInboxRebuilt;
            _syncGachas.Added -= OnSyncGachaAdded;
            _syncGachas.Removed -= OnSyncGachaRemoved;
            _syncCumulativePacks.ItemAdded -= OnSyncCumulativePackItemAdded;
            _syncCumulativePacks.ItemRemoved -= OnSyncCumulativePackItemRemoved;
            _syncFreeInventoryItems.Added -= OnSyncFreeItemAdded;
            _syncFreeInventoryItems.Removed -= OnSyncFreeItemRemoved;
            _syncRewardsBoxes.Added -= OnSyncRewardsBoxesAdded;
            _syncRewardsBoxes.Removed -= OnSyncRewardsBoxesRemoved;
        }

        // PORTED_RVA: 0x493d720
        private void OnItemAdded(IShopInbox inbox, IShopInboxItem item)
        {
            AddInboxItem(item);
        }

        // PORTED_RVA: 0x493d728
        private void OnItemRemoved(IShopInbox inbox, IShopInboxItem item)
        {
            IInboxItemControllerDataProvider provider = _shopItemDataProviders[item];
            _shopItemDataProviders.Remove(item);
            RemoveItem(provider);
        }

        // PORTED_RVA: 0x493d850
        public void RemoveItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            DetachItem(itemDataProvider);
            Remove(itemDataProvider);
            if (itemDataProvider.IsOnTop)
            {
                RemoveTopItem(itemDataProvider);
            }
        }

        // PORTED_RVA: 0x493d94c
        private void RemoveTopItem(IInboxItemControllerDataProvider itemDataProvider)
        {
            foreach (KeyValuePair<int, IInboxItemControllerDataProvider> pair in _topItems)
            {
                if (pair.Value == itemDataProvider)
                {
                    _topItems.Remove(pair);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x493dab4
        private void OnCollectionChanged(IShopInbox inbox)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x493dad4
        private void OnSyncAvailableChanged()
        {
            if (_syncAvailableFlag.IsActive)
            {
                Rebuilt();
            }
        }

        // PORTED_RVA: 0x493e0a0
        private void OnSyncItemAdded(IInboxItem item)
        {
            AddToNewSyncItems(item);
            AddSyncItem(item);
            CallChanged();
        }

        // PORTED_RVA: 0x493e0f0
        private void AddSyncItem(IInboxItem item)
        {
            SyncInboxItemControllerDataProvider provider = new SyncInboxItemControllerDataProvider(item, _syncInbox.Description.ItemLifetime, _newSyncItems);
            _syncItemDataProviders.Add(item.Id, provider);
            AddItem(provider);
        }

        // PORTED_RVA: 0x493e354
        private void OnSyncItemRemoved(IInboxItem item)
        {
            RemoveFromNewSyncItems(item);
            IInboxItemControllerDataProvider provider = _syncItemDataProviders[item.Id];
            _syncItemDataProviders.Remove(item.Id);
            RemoveItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493e590
        private void OnSyncInboxRebuilt()
        {
            Rebuilt();
        }

        // PORTED_RVA: 0x493daf4
        private void Rebuilt()
        {
            Detach();
            foreach (IInboxItemControllerDataProvider item in Items)
            {
                DetachItem(item);
            }

            Clear();
            _shopItemDataProviders.Clear();
            _syncItemDataProviders.Clear();
            _syncGachaItemDataProviders.Clear();
            _syncCumulativePackItemDataProviders.Clear();
            _syncFreeItemDataProviders.Clear();
            _syncRewardsBoxesDataProviders.Clear();
            _topItems.Clear();
            FillAndSortInboxItems();
            Attach();
        }

        // PORTED_RVA: 0x493e594
        private void OnSyncGachaAdded(string id)
        {
            IGachaModel gacha = _syncGachas[id];
            SyncGachaViewDescription viewDescription = _manager.References.SyncGachaViewDescriptions[gacha.Id];
            if (!viewDescription.HideInbox)
            {
                AddToNewSyncItems(gacha);
                SyncGachaInboxItemControllerDataProvider provider = new SyncGachaInboxItemControllerDataProvider(gacha, viewDescription, _newSyncItems);
                _syncGachaItemDataProviders.Add(gacha.Id, provider);
                AddItem(provider);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x493e87c
        private void OnSyncGachaRemoved(string id)
        {
            IGachaModel gacha = _syncGachas[id];
            SyncGachaViewDescription viewDescription = _manager.References.SyncGachaViewDescriptions[gacha.Id];
            if (!viewDescription.HideInbox)
            {
                IInboxItemControllerDataProvider provider = _syncGachaItemDataProviders[id];
                RemoveFromNewSyncItems(gacha);
                _syncGachaItemDataProviders.Remove(id);
                RemoveItem(provider);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x493eb20
        private void OnSyncCumulativePackItemAdded(ICumulativePacks model, ICumulativePackItem item)
        {
            AddToNewSyncItems(item);
            SyncCumulativePackViewDescription viewDescription = _manager.References.SyncCumulativePackViewDescriptions[item.Description.Id];
            SyncCumulativePackInboxItemControllerDataProvider provider = new SyncCumulativePackInboxItemControllerDataProvider(item, viewDescription, _newSyncItems);
            _syncCumulativePackItemDataProviders.Add(item.Id, provider);
            AddItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493ede8
        private void OnSyncCumulativePackItemRemoved(ICumulativePacks model, ICumulativePackItem item)
        {
            RemoveFromNewSyncItems(item);
            IInboxItemControllerDataProvider provider = _syncCumulativePackItemDataProviders[item.Id];
            _syncCumulativePackItemDataProviders.Remove(item.Id);
            RemoveItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493f024
        private void OnSyncFreeItemAdded(IFreeInventoryItemModel item)
        {
            AddToNewSyncItems(item);
            SyncFreeInboxItemControllerDataProvider provider = new SyncFreeInboxItemControllerDataProvider(item, _newSyncItems);
            _syncFreeItemDataProviders.Add(item.Description.Id, provider);
            AddItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493f240
        private void OnSyncFreeItemRemoved(IFreeInventoryItemModel item)
        {
            RemoveFromNewSyncItems(item);
            IInboxItemControllerDataProvider provider = _syncFreeItemDataProviders[item.Description.Id];
            _syncFreeItemDataProviders.Remove(item.Description.Id);
            RemoveItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493f558
        private void OnSyncRewardsBoxesAdded(IRewardsBoxModel model)
        {
            AddToNewSyncItems(model);
            SyncRewardsBoxesViewDescription viewDescription = _manager.References.SyncRewardsBoxesViewDescriptions[model.Id];
            SyncRewardsBoxesControllerDataProvider provider = new SyncRewardsBoxesControllerDataProvider(model, viewDescription, _newSyncItems);
            _syncRewardsBoxesDataProviders.Add(model.Id, provider);
            AddItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493f7b4
        private void OnSyncRewardsBoxesRemoved(IRewardsBoxModel model)
        {
            RemoveFromNewSyncItems(model);
            IInboxItemControllerDataProvider provider = _syncRewardsBoxesDataProviders[model.Id];
            _syncRewardsBoxesDataProviders.Remove(model.Id);
            RemoveItem(provider);
            CallChanged();
        }

        // PORTED_RVA: 0x493cc3c
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x493f9f8
        public void Dispose()
        {
            Detach();
        }
    }
}
