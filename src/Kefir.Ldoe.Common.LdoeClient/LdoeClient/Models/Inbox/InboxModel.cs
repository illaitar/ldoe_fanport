// PORTED_CLASS: LdoeClient.Models.Inbox.InboxModel
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle;
using Models.Model.Inbox;
using Models.Model.InboxItems;

namespace LdoeClient.Models.Inbox
{
    public class InboxModel : IInboxModel
    {
        private readonly IInbox _inbox;
        private readonly ITickModel _tickModel;
        private readonly INow _userNow;
        private readonly List<IInboxItem> _itemsToUpdate = new List<IInboxItem>();
        private readonly List<IInboxItem> _itemsToRemove = new List<IInboxItem>();

        // PORTED_RVA: 0x898dc64
        // PORTED_RVA: 0x898dd00
        public event InboxItemAdded OnItemAdded;

        // PORTED_RVA: 0x898dd9c
        // PORTED_RVA: 0x898de38
        public event InboxItemRemoved OnItemRemoved;

        // PORTED_RVA: 0x898ded4
        // PORTED_RVA: 0x898df70
        public event InboxRebuilt OnInboxRebuilt;

        // PORTED_RVA: 0x898e00c
        public List<IInboxItem> Items { get; } = new List<IInboxItem>();

        // PORTED_RVA: 0x898fad0
        public IInboxDescription Description => _inbox.Description;

        // PORTED_RVA: 0x898e014
        public InboxModel(IInbox inbox, ITickModel tickModel, INow userNow)
        {
            _inbox = inbox;
            _tickModel = tickModel;
            _userNow = userNow;
            FillSortInboxItems();
            Attach();
        }

        // PORTED_RVA: 0x898e9dc
        public void Rebuild()
        {
            Detach();
            foreach (var item in Items)
            {
                item.ItemChanged -= OnInboxItemChanged;
            }

            _itemsToUpdate.Clear();
            _itemsToRemove.Clear();
            Items.Clear();
            FillSortInboxItems();
            Attach();
            OnInboxRebuilt?.Invoke();
        }

        // PORTED_RVA: 0x898e138
        private void FillSortInboxItems()
        {
            foreach (var key in _inbox.Keys)
            {
                IInboxItem item = _inbox[key];
                if (_userNow.Get > item.ExpiringTs)
                {
                    continue;
                }

                Items.Add(item);
                item.ItemChanged += OnInboxItemChanged;
            }

            Items.Sort(SortItemsComparer);
            FillItemsToUpdate();
        }

        // PORTED_RVA: 0x898f220
        private void OnInboxItemChanged(IInboxItem item, long ts, int amount)
        {
            Items.Sort(SortItemsComparer);
            FillItemsToUpdate();
        }

        // PORTED_RVA: 0x898f2cc
        private static int SortItemsComparer(IInboxItem x, IInboxItem y)
        {
            return (int)(x.ExpiringTs - y.ExpiringTs);
        }

        // PORTED_RVA: 0x898eef8
        private void FillItemsToUpdate()
        {
            _itemsToUpdate.Clear();
            if (Items.Count < 1)
            {
                return;
            }

            long firstExpiringTs = Items[0].ExpiringTs;
            foreach (var item in Items)
            {
                if (item.ExpiringTs != firstExpiringTs)
                {
                    break;
                }

                _itemsToUpdate.Add(item);
            }
        }

        // PORTED_RVA: 0x898e790
        private void Attach()
        {
            _inbox.ItemAdded += OnInboxItemAdded;
            _inbox.ItemRemoved += OnInboxItemRemoved;
            _tickModel.Tick += OnTick;
        }

        // PORTED_RVA: 0x898eca4
        private void Detach()
        {
            _inbox.ItemAdded -= OnInboxItemAdded;
            _inbox.ItemRemoved -= OnInboxItemRemoved;
            _tickModel.Tick -= OnTick;
        }

        // PORTED_RVA: 0x898f3dc
        private void OnInboxItemAdded(IInbox inbox, IInboxItem item)
        {
            Items.Add(item);
            FillItemsToUpdate();
            item.ItemChanged += OnInboxItemChanged;
            OnItemAdded?.Invoke(item);
        }

        // PORTED_RVA: 0x898f578
        private void OnInboxItemRemoved(IInbox inbox, IInboxItem item)
        {
            TryRemoveItem(item);
            FillItemsToUpdate();
        }

        // PORTED_RVA: 0x898f6fc
        private void OnTick()
        {
            foreach (var item in _itemsToUpdate)
            {
                if (_userNow.Get > item.ExpiringTs)
                {
                    _itemsToRemove.Add(item);
                }
            }

            if (_itemsToRemove.Count > 0)
            {
                foreach (var item in _itemsToRemove)
                {
                    TryRemoveItem(item);
                }

                _itemsToRemove.Clear();
                FillItemsToUpdate();
            }
        }

        // PORTED_RVA: 0x898f594
        private void TryRemoveItem(IInboxItem item)
        {
            if (!Items.Contains(item))
            {
                return;
            }

            item.ItemChanged -= OnInboxItemChanged;
            Items.Remove(item);
            OnItemRemoved?.Invoke(item);
        }
    }
}
