// PORTED_CLASS: Assets.Core.Models.NPC.UI.Claim.Selector`1
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.NPC.UI.Claim
{
    public class Selector<T> : IDisposable where T : class, ISelectedItem
    {
        private readonly IList<T> _items;

        // PORTED_RVA: 0x7a8262c
        public event Action SelectionChanged;

        // PORTED_RVA: 0x7a82764
        public T Current { get; private set; }

        // PORTED_RVA: 0x7a82774
        public Selector(IEnumerable<T> items)
        {
            _items = new List<T>(items);
        }

        // PORTED_RVA: 0x7a827e0
        public void Init()
        {
            foreach (T item in _items)
            {
                item.Selected += OnItemSelected;
            }
        }

        // PORTED_RVA: 0x7a82b58
        private void OnItemSelected(ISelectedItem selectedItem)
        {
            Current = (T)selectedItem;
            foreach (T item in _items)
            {
                item.OnSelected(selectedItem);
            }
            CallSelectionChanged();
        }

        // PORTED_RVA: 0x7a82f0c
        public void AddItems(IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                AddItem(item);
            }
        }

        // PORTED_RVA: 0x7a831d4
        public void AddItem(ISelectedItem item)
        {
            item.Selected += OnItemSelected;
            _items.Add((T)item);
        }

        // PORTED_RVA: 0x7a8338c
        public void RemoveItem(T item)
        {
            item.Selected -= OnItemSelected;
            _items.Remove(item);
        }

        // PORTED_RVA: 0x7a83500
        public void Select(int index)
        {
            _items[index].Select();
        }

        // PORTED_RVA: 0x7a83638
        public void ClearSelected()
        {
            T current = Current;
            Current = null;
            if (current != null)
            {
                current.DeSelect();
            }
            CallSelectionChanged();
        }

        // PORTED_RVA: 0x7a8370c
        private void CallSelectionChanged()
        {
            SelectionChanged?.Invoke();
        }

        // PORTED_RVA: 0x7a83728
        public void ClearItems()
        {
            foreach (T item in _items)
            {
                item.Selected -= OnItemSelected;
            }
            _items.Clear();
            Current = null;
        }

        // PORTED_RVA: 0x7a83b38
        public void Dispose()
        {
            ClearItems();
            SelectionChanged = null;
        }
    }
}
