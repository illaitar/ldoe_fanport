// PORTED_CLASS: Assets.Core.Models.Shop.ShopInbox.ShopInbox
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInbox
{
    public class ShopInbox : IShopInbox, IModel, ISerializableObject
    {
        private const string DefaultItemType = "stack";
        private readonly List<IShopInboxItem> _items = new List<IShopInboxItem>();
        private long _index;
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5bd3a38
        // PORTED_RVA: 0x5bd3ad4
        public event ShopInboxHandler ItemChanged;

        // PORTED_RVA: 0x5bd3b70
        // PORTED_RVA: 0x5bd3c0c
        public event ShopInboxAddedHandler ItemAdded;

        // PORTED_RVA: 0x5bd3ca8
        // PORTED_RVA: 0x5bd3d44
        public event ShopInboxAddedHandler ItemRemoved;

        // PORTED_RVA: 0x5bd3a28
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5bd3a30
        public ShopInboxItemsDescription Description { get; }

        // PORTED_RVA: 0x5bd3de0
        public List<IShopInboxItem> Items => _items;

        // PORTED_RVA: 0x5bd3de8
        public ShopInbox(EntityContext context, IDictionary<string, object> initNode, ShopInboxItemsDescription description)
        {
            _context = context;
            foreach (IDictionary<string, object> rawItem in initNode.GetNodeList("items"))
            {
                string itemId = rawItem.TryGetValue("id", out object idVal) ? idVal.ToString() : GetItemId(rawItem);
                if (!description.Items.TryGetValue(itemId, out ShopInboxItemDescription itemDescription))
                {
                    AnalyticsManager.TrackClientError("shop_inbox_missing_item", itemId);
                    continue;
                }

                ShopInboxItemGroupDescription groupDescription = description.Groups[itemDescription.GroupId];
                IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(
                    groupDescription.Type,
                    new object[] { rawItem, groupDescription, description.Items[itemId] });
                _context.Player.InventoryDB.Add(item);
                AddItem(item, true);
            }

            _index = initNode.GetLong("index", 0L);
            Description = description;
        }

        // PORTED_RVA: 0x5bd45f4
        private string GetItemId(IDictionary<string, object> rawItem)
        {
            if (rawItem.ContainsKey("type"))
            {
                string type = rawItem["type"].ToString();
                return type == DefaultItemType ? rawItem["stack"].ToString() : rawItem["gacha"].ToString();
            }

            return rawItem["stack"].ToString();
        }

        // PORTED_RVA: 0x5bd4914
        public void Add(string itemId, int count, IEntity player, IDictionary<string, object> initNode = default)
        {
            if (initNode == null)
            {
                initNode = new Dictionary<string, object>();
            }

            ShopInboxItemDescription itemDescription = _context.References.ShopInboxItemsDescription.Items[itemId];
            ShopInboxItemGroupDescription groupDescription = _context.References.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
            initNode["count"] = count;
            initNode["is_new"] = true;
            IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(
                groupDescription.Type,
                new object[] { initNode, groupDescription, itemDescription });
            Add(item, player);
        }

        // PORTED_RVA: 0x5bd4cc0
        public void Add(IShopInboxItem item, IEntity player)
        {
            int remaining = item.Count;
            while (remaining > 0)
            {
                IShopInboxItem existing = GetSameNotFullItem(item, player);
                IDictionary<string, object> cloneInitData = item.GetCloneInitData();
                if (existing != null && existing.CheckMerge(item))
                {
                    cloneInitData["count"] = remaining;
                    IShopInboxItem mergeItem = FactoryManager.Factory.Build<IShopInboxItem>(
                        item.GroupDescription.Type,
                        new object[] { cloneInitData, item.GroupDescription, item.Description });
                    existing.Merge(mergeItem);
                    return;
                }

                int chunkCount = Math.Min(remaining, item.GroupDescription.MaxAmount);
                cloneInitData["count"] = chunkCount;
                cloneInitData["is_new"] = item.IsNew;
                IShopInboxItem newItem = FactoryManager.Factory.Build<IShopInboxItem>(
                    item.GroupDescription.Type,
                    new object[] { cloneInitData, item.GroupDescription, item.Description });
                newItem.Init(player, _index);
                AddItem(newItem, false);
                remaining -= chunkCount;
                _index++;
            }
        }

        // PORTED_RVA: 0x5bd5910
        public IShopInboxItem GetItem(string id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Description.Id == id)
                {
                    return _items[i];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5bd5a5c
        public IShopInboxItem GetItem(long uid)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Uid == uid)
                {
                    return _items[i];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5bd5b98
        public List<IShopInboxItem> GetItems(string id)
        {
            List<IShopInboxItem> result = new List<IShopInboxItem>();
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Description.Id == id)
                {
                    result.Add(_items[i]);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x5bd5d88
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("index", _index);
            writer.NextValue();
            writer.WriteKey("items");
            writer.WriteArrayStart();
            bool hasPrev = false;
            foreach (IShopInboxItem item in _items)
            {
                if (item.IsSerializable)
                {
                    if (hasPrev)
                    {
                        writer.NextValue();
                    }

                    writer.WriteValue(item);
                    hasPrev = true;
                }
            }

            writer.WriteArrayEnd();
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5bd56a8
        private IShopInboxItem GetSameNotFullItem(IShopInboxItem newItem, IEntity player)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                IShopInboxItem existing = _items[i];
                if (existing.CheckMerge(newItem) && existing.Description.Id == newItem.Description.Id && existing.Check(player))
                {
                    return existing;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x5bd4834
        private void AddItem(IShopInboxItem newItem, bool isSilent = false)
        {
            _items.Add(newItem);
            AttachItem(newItem);
            if (!isSilent)
            {
                CallItemAdded(newItem);
            }
        }

        // PORTED_RVA: 0x5bd64c0
        public void RemoveItem(IShopInboxItem item)
        {
            DetachItem(item);
            _items.Remove(item);
            CallItemRemoved(item);
        }

        // PORTED_RVA: 0x5bd62ec
        private void AttachItem(IShopInboxItem item)
        {
            item.Changed += OnItemChanged;
            item.Ended += OnItemEnded;
        }

        // PORTED_RVA: 0x5bd6530
        private void DetachItem(IShopInboxItem item)
        {
            item.Changed -= OnItemChanged;
            item.Ended -= OnItemEnded;
        }

        // PORTED_RVA: 0x5bd6708
        private void OnItemChanged(IShopInboxItem shopInboxItem, int oldValue, int newValue)
        {
            CallChanged(newValue == 0);
        }

        // PORTED_RVA: 0x5bd6810
        private void OnItemEnded(IShopInboxItem item)
        {
            RemoveItem(item);
        }

        // PORTED_RVA: 0x5bd6714
        private void CallChanged(bool skipCrypto = false)
        {
            ItemChanged?.Invoke(this);
            if (!skipCrypto)
            {
                CryptoManager.LastChangeTs++;
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5bd6488
        private void CallItemAdded(IShopInboxItem item)
        {
            ItemAdded?.Invoke(this, item);
            CallChanged(false);
        }

        // PORTED_RVA: 0x5bd66d0
        private void CallItemRemoved(IShopInboxItem item)
        {
            ItemRemoved?.Invoke(this, item);
            CallChanged(false);
        }
    }
}
