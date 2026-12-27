// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopNewItemsTracker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Models.Users;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public sealed class EndGameShopNewItemsTracker
    {
        [Serializable]
        private class SnapshotData
        {
            public List<CategoryData> categories;

            // PORTED_RVA: 0x4e20384
            public SnapshotData()
            {
                categories = new List<CategoryData>();
            }
        }

        [Serializable]
        private class CategoryData
        {
            public string categoryId;
            public List<string> items;

            // PORTED_RVA: 0x4e2040c
            public CategoryData()
            {
                items = new List<string>();
            }
        }

        private readonly string _prefsKey;
        private readonly Dictionary<string, HashSet<string>> _currentByCategory;
        private readonly HashSet<string> _newItems;
        private readonly HashSet<string> _unseenItems;
        private readonly Dictionary<string, int> _newCountByCategory;
        private readonly HashSet<string> _visitedCategories;
        private Dictionary<string, HashSet<string>> _prevByCategory;

        public static event Action<string> SnapshotSaved;
        public event Action Changed;

        // PORTED_RVA: 0x4e1f668
        public string PrefsKey => _prefsKey;

        // PORTED_RVA: 0x4e18524
        public EndGameShopNewItemsTracker(string shopId, int shopVersion)
        {
            _currentByCategory = new Dictionary<string, HashSet<string>>();
            _newItems = new HashSet<string>();
            _unseenItems = new HashSet<string>();
            _newCountByCategory = new Dictionary<string, int>();
            _visitedCategories = new HashSet<string>();
            _prevByCategory = new Dictionary<string, HashSet<string>>();
            _prefsKey = string.Format("shop_new_snapshot:{0}:v{1}", shopId, shopVersion);
        }

        // PORTED_RVA: 0x4e1f670
        public static IEnumerable<ValueTuple<string, string>> EnumerateItems(EndGameShopDescription shopDescription)
        {
            foreach (EndGameShopCategoryDescription category in shopDescription.Categories.Values)
            {
                foreach (EndGameShopBlockDescription block in category.Blocks)
                {
                    foreach (string slotKey in block.Slots.Keys)
                    {
                        yield return (slotKey, category.Id);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4e1f724
        public bool HasUnseenItems(EndGameShopDescription shopDescription, EndGameShop shop)
        {
            Dictionary<string, HashSet<string>> snapshot = LoadSnapshot(_prefsKey);
            foreach ((string itemKey, string categoryId) in EnumerateItems(shopDescription))
            {
                if (string.IsNullOrEmpty(itemKey) || string.IsNullOrEmpty(categoryId))
                {
                    continue;
                }

                if (shop.GetSlot(itemKey).IsSoldOut)
                {
                    continue;
                }

                if (!snapshot.TryGetValue(categoryId, out HashSet<string> items) || !items.Contains(itemKey))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x4e198dc
        public void BeginVisit()
        {
            _prevByCategory = LoadSnapshot(_prefsKey);
            _currentByCategory.Clear();
            _newItems.Clear();
            _unseenItems.Clear();
            _newCountByCategory.Clear();
            _visitedCategories.Clear();
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x4e199d4
        public void RegisterCurrentItem(string itemKey, string categoryId, bool isSoldOut = false)
        {
            if (string.IsNullOrEmpty(itemKey) || string.IsNullOrEmpty(categoryId))
            {
                return;
            }

            if (!_currentByCategory.TryGetValue(categoryId, out HashSet<string> currentSet))
            {
                currentSet = new HashSet<string>();
                _currentByCategory[categoryId] = currentSet;
            }

            if (currentSet.Add(itemKey) && !isSoldOut)
            {
                if (!_prevByCategory.TryGetValue(categoryId, out HashSet<string> prevSet) || !prevSet.Contains(itemKey))
                {
                    _newItems.Add(itemKey);
                    _unseenItems.Add(itemKey);
                    _newCountByCategory[categoryId] = GetNewCount(categoryId) + 1;
                }
            }
        }

        // PORTED_RVA: 0x4e1bd9c
        public bool IsNew(string itemKey)
        {
            return !string.IsNullOrEmpty(itemKey) && _newItems.Contains(itemKey);
        }

        // PORTED_RVA: 0x4e1ff1c
        public bool IsUnseen(string itemKey)
        {
            return !string.IsNullOrEmpty(itemKey) && _unseenItems.Contains(itemKey);
        }

        // PORTED_RVA: 0x4e1fe8c
        public int GetNewCount(string categoryId)
        {
            if (!string.IsNullOrEmpty(categoryId) && _newCountByCategory.TryGetValue(categoryId, out int count))
            {
                return count;
            }
            return 0;
        }

        // PORTED_RVA: 0x4e15ff0
        public bool HasCategoryNotify(string categoryId)
        {
            return GetNewCount(categoryId) > 0;
        }

        // PORTED_RVA: 0x4e1ff94
        public void MarkItemShown(string itemKey, string categoryId)
        {
            if (string.IsNullOrEmpty(itemKey) || string.IsNullOrEmpty(categoryId))
            {
                return;
            }

            if (_unseenItems.Remove(itemKey))
            {
                if (_newCountByCategory.TryGetValue(categoryId, out int count))
                {
                    _newCountByCategory[categoryId] = Math.Max(0, count - 1);
                }
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4e1a4ec
        public void MarkCategoryVisited(string categoryId)
        {
            if (!string.IsNullOrEmpty(categoryId) && _visitedCategories.Add(categoryId))
            {
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4e1bfcc
        public void MarkItemSeen(string itemKey, string categoryId)
        {
            if (string.IsNullOrEmpty(itemKey) || string.IsNullOrEmpty(categoryId))
            {
                return;
            }

            bool removedNew = _newItems.Remove(itemKey);
            if (_unseenItems.Remove(itemKey) && _newCountByCategory.TryGetValue(categoryId, out int count))
            {
                _newCountByCategory[categoryId] = Math.Max(0, count - 1);
            }

            if (removedNew)
            {
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x4e19bc4
        public void CommitVisitedCategories()
        {
            foreach (KeyValuePair<string, HashSet<string>> kvp in _currentByCategory)
            {
                HashSet<string> savedSet = new HashSet<string>(kvp.Value);
                savedSet.ExceptWith(_unseenItems);
                _prevByCategory[kvp.Key] = savedSet;
            }
            SaveSnapshot(_prefsKey, _prevByCategory);
            SnapshotSaved?.Invoke(_prefsKey);
        }

        // PORTED_RVA: 0x4e1fad8
        private Dictionary<string, HashSet<string>> LoadSnapshot(string key)
        {
            Dictionary<string, HashSet<string>> result = new Dictionary<string, HashSet<string>>();
            string json = LdoePlayerPrefs.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(json))
            {
                return result;
            }

            SnapshotData data = JsonUtility.FromJson<SnapshotData>(json);
            if (data?.categories == null)
            {
                return result;
            }

            foreach (CategoryData category in data.categories)
            {
                if (category == null || string.IsNullOrEmpty(category.categoryId))
                {
                    continue;
                }

                HashSet<string> itemSet = new HashSet<string>();
                if (category.items != null)
                {
                    foreach (string item in category.items)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            itemSet.Add(item);
                        }
                    }
                }
                result[category.categoryId] = itemSet;
            }
            return result;
        }

        // PORTED_RVA: 0x4e200a0
        private void SaveSnapshot(string key, Dictionary<string, HashSet<string>> snapshot)
        {
            SnapshotData data = new SnapshotData();
            foreach (KeyValuePair<string, HashSet<string>> kvp in snapshot)
            {
                CategoryData category = new CategoryData
                {
                    categoryId = kvp.Key,
                    items = new List<string>(kvp.Value)
                };
                data.categories.Add(category);
            }
            LdoePlayerPrefs.SetString(key, JsonUtility.ToJson(data));
        }
    }
}
