// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxCollectionSorter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers
{
    public class InboxCollectionSorter
    {
        private readonly GameManager _manager;
        private readonly List<IInboxItemControllerDataProvider> _currentFilteredItems;
        private readonly IDictionary<string, IInboxFilter> _filters = new Dictionary<string, IInboxFilter>();
        private readonly ICollection<IInboxFilter> _activeFilters = new HashSet<IInboxFilter>();
        private readonly InboxNameSearchFilter _nameSearchFilter;
        private readonly List<IInboxItemControllerDataProvider> _searchBaseItems = new List<IInboxItemControllerDataProvider>();
        private bool _searchBaseDirty = true;
        private SortedInboxItemsViewCollection _collection;
        private string _currentTabTag;

        // PORTED_RVA: 0x4927ce4
        // PORTED_RVA: 0x4927d94
        public event Action<bool> FilterChanged;

        // PORTED_RVA: 0x4927e44
        public bool HasSearchText => _nameSearchFilter.HasSearchText;

        // PORTED_RVA: 0x4927e90
        public ICollection CurrentFilteredItems => _currentFilteredItems;

        // PORTED_RVA: 0x4927e98
        public InboxCollectionSorter(GameManager manager)
        {
            _manager = manager;
            _currentFilteredItems = new List<IInboxItemControllerDataProvider>();
            _nameSearchFilter = new InboxNameSearchFilter(manager);
            foreach (KeyValuePair<string, InboxFilterCategoryDescription> kv in manager.References.ShopInboxItemsDescription.FilteringCategories)
            {
                _filters.Add(kv.Key, FactoryManager.Factory.Build<IInboxFilter>(kv.Value.Type, kv.Key, manager));
            }

            _filters.Add("sync", new SyncInboxFilter(manager));
            _filters.Add("single", new SingleInboxFilter(manager));
        }

        // PORTED_RVA: 0x49286e4
        public void Init(SortedInboxItemsViewCollection collection)
        {
            _collection = collection;
            _collection.Changed += OnCollectionChanged;
        }

        // PORTED_RVA: 0x492878c
        private void OnCollectionChanged(SortedInboxItemsViewCollection collection)
        {
            OnTabSwitch(_currentTabTag);
        }

        // PORTED_RVA: 0x4928c60
        private void FilterCollection()
        {
            if (_nameSearchFilter.HasSearchText)
            {
                RebuildSearchBase();
                _currentFilteredItems.Clear();
                _currentFilteredItems.AddRange(_searchBaseItems);
                _nameSearchFilter.Filter(_currentFilteredItems, _currentTabTag);
                return;
            }

            foreach (IInboxFilter filter in _activeFilters)
            {
                filter.Filter(_currentFilteredItems, _currentTabTag);
            }

            _searchBaseDirty = true;
        }

        // PORTED_RVA: 0x4929a54
        public bool SetSearchText(string text)
        {
            string prevText = _nameSearchFilter.SearchText;
            _nameSearchFilter.SetSearchText(text);
            bool changed = _nameSearchFilter.SearchText != prevText;
            if (changed)
            {
                if (!_nameSearchFilter.HasSearchText)
                {
                    OnTabSwitch(_currentTabTag);
                }
                else
                {
                    if (_searchBaseDirty)
                    {
                        RebuildSearchBase();
                    }

                    _currentFilteredItems.Clear();
                    _currentFilteredItems.AddRange(_searchBaseItems);
                    _nameSearchFilter.Filter(_currentFilteredItems, _currentTabTag);
                    FilterChanged?.Invoke(false);
                }
            }

            return changed;
        }

        // PORTED_RVA: 0x4929048
        private void RebuildSearchBase()
        {
            _searchBaseItems.Clear();
            _searchBaseItems.AddRange(_collection);
            foreach (IInboxFilter filter in _activeFilters)
            {
                if (filter is SingleInboxFilter || filter is SyncInboxFilter)
                {
                    filter.Filter(_searchBaseItems, _currentTabTag);
                }
            }

            _searchBaseDirty = false;
        }

        // PORTED_RVA: 0x4929bd4
        public void ChangeFilterCategory(params string[] filteringCategories)
        {
            _activeFilters.Clear();
            for (int i = 0; i < filteringCategories.Length; i++)
            {
                _activeFilters.Add(_filters[filteringCategories[i]]);
            }

            OnTabSwitch(_currentTabTag);
            FilterChanged?.Invoke(true);
        }

        // PORTED_RVA: 0x4928794
        public void OnTabSwitch(string tabTag)
        {
            bool tabChanged = _currentTabTag != tabTag;
            _currentFilteredItems.Clear();
            _currentFilteredItems.AddRange(_collection);
            _currentTabTag = tabTag;
            _searchBaseDirty = true;
            if (tabTag == "single")
            {
                _activeFilters.Add(_filters["single"]);
                _activeFilters.Remove(_filters["sync"]);
            }
            else if (tabTag == "sync")
            {
                _activeFilters.Add(_filters["sync"]);
                _activeFilters.Remove(_filters["single"]);
            }

            FilterCollection();
            FilterChanged?.Invoke(tabChanged);
        }

        // PORTED_RVA: 0x4929df4
        public void Dispose()
        {
            _collection.Changed -= OnCollectionChanged;
        }

        // PORTED_RVA: 0x4929e84
        public int GetInvisibleItemsCount(SortedInboxItemsViewCollection sortedInboxItemsViewCollection)
        {
            InboxFilterCategoryDescription allItemsDesc = _manager.References.ShopInboxItemsDescription.FilteringCategories["all"];
            return sortedInboxItemsViewCollection.Count(ip =>
                ip.GetItemTags(_manager).Contains("invisible") ||
                allItemsDesc.InvisibleItemsIds.Contains(ip.ItemId));
        }
    }
}
