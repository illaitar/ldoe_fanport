// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualList`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class VirtualList<TItem> : IVirtualListViewportHandler, IDisposable where TItem : class, IVirtualListItem
    {
        private readonly IVirtualListViewport _viewport;
        private readonly VirtualListLayout _layout;
        private readonly IVirtualListSource<TItem> _source;
        private readonly int _overscan;
        private readonly int _itemsPerUpdate;
        private readonly Dictionary<int, TItem> _live = new Dictionary<int, TItem>();
        private readonly List<int> _releasedIndices = new List<int>();
        private readonly VisualElement _leadingSpacer;
        private int _first;
        private int _last = -1;
        private bool _isUpdating;
        private bool _isScheduled;
        private bool _isAcquireFailureReported;

        // PORTED_RVA: 0x7f3bba8
        public IReadOnlyCollection<TItem> LiveItems => _live.Values;

        // PORTED_RVA: 0x7f3bbc8
        public bool HasPendingItems => _isScheduled;

        // PORTED_RVA: 0x7f3b928
        public VirtualList(
            IVirtualListViewport viewport,
            VirtualListLayout layout,
            IVirtualListSource<TItem> source,
            VisualElement leadingSpacer,
            int overscan = 1,
            int itemsPerUpdate = 0)
        {
            _viewport = viewport;
            _layout = layout;
            _source = source;
            _leadingSpacer = leadingSpacer;
            _overscan = Math.Max(0, overscan);
            _itemsPerUpdate = Math.Max(0, itemsPerUpdate);
            _viewport.Handler = this;
        }

        // PORTED_RVA: 0x7f3bbd0
        public bool TryGetItem(int index, out TItem item)
        {
            return _live.TryGetValue(index, out item);
        }

        // PORTED_RVA: 0x7f3bbf0
        public void Update()
        {
            if (_isUpdating)
            {
                return;
            }

            _isUpdating = true;
            try
            {
                UpdateWindow();
            }
            finally
            {
                _isUpdating = false;
            }
        }

        // PORTED_RVA: 0x7f3bc84
        public void ReleaseAll()
        {
            _isScheduled = false;
            _viewport.CancelSchedule();
            ReleaseOutside(0, -1);
            _first = 0;
            _last = -1;
            ApplyContentExtent();
        }

        // PORTED_RVA: 0x7f3bcd0
        public void OnViewportChanged()
        {
            Update();
        }

        // PORTED_RVA: 0x7f3bce0
        public void OnViewportScheduled()
        {
            _isScheduled = false;
            Update();
        }

        // PORTED_RVA: 0x7f3bcf4
        public void Dispose()
        {
            _viewport.Handler = null;
            _viewport.CancelSchedule();
            _isScheduled = false;
            _releasedIndices.Clear();
            foreach (KeyValuePair<int, TItem> pair in _live)
            {
                _source.Release(pair.Key, pair.Value);
            }

            _live.Clear();
        }

        // PORTED_RVA: 0x7f3c070
        private void UpdateWindow()
        {
            if (!_layout.TryGetRange(_viewport.Offset, _viewport.Extent, _overscan, out int first, out int last))
            {
                ReleaseOutside(0, -1);
                _first = 0;
                _last = -1;
                ApplyContentExtent();
                return;
            }

            ReleaseOutside(first, last);
            bool hasMore = AcquireMissing(first, last);
            ArrangeChildren(first, last);
            _first = first;
            _last = last;
            ApplyContentExtent();
            if (hasMore)
            {
                Schedule();
                return;
            }

            if (_isScheduled)
            {
                _isScheduled = false;
                _viewport.CancelSchedule();
            }
        }

        // PORTED_RVA: 0x7f3c24c
        private bool AcquireMissing(int first, int last)
        {
            int acquired = 0;
            for (int i = first; i <= last; i++)
            {
                if (IsCollapsed(i) || _live.ContainsKey(i))
                {
                    continue;
                }

                if (_itemsPerUpdate > 0 && acquired >= _itemsPerUpdate)
                {
                    return true;
                }

                TItem item = _source.Acquire(i);
                if (item == null)
                {
                    ReportAcquireFailure(i);
                    return false;
                }

                _live.Add(i, item);
                acquired++;
            }

            return false;
        }

        // PORTED_RVA: 0x7f3c3a8
        private void ArrangeChildren(int first, int last)
        {
            VisualElement container = _viewport.Container;
            int childIndex = 0;
            if (_leadingSpacer != null)
            {
                if (_leadingSpacer.parent != container)
                {
                    container.Insert(0, _leadingSpacer);
                }

                childIndex = 1;
            }

            for (int i = first; i <= last; i++)
            {
                if (!_live.TryGetValue(i, out TItem item) || item.Element == null)
                {
                    continue;
                }

                VisualElement element = item.Element;
                if (element.parent != container || container.IndexOf(element) != childIndex)
                {
                    container.Insert(childIndex, element);
                }

                SetExtent(element, _layout.GetExtent(i));
                childIndex++;
            }
        }

        // PORTED_RVA: 0x7f3c594
        private void ReleaseOutside(int first, int last)
        {
            _releasedIndices.Clear();
            foreach (KeyValuePair<int, TItem> pair in _live)
            {
                int index = pair.Key;
                if (index < first || index > last || IsCollapsed(index))
                {
                    _releasedIndices.Add(index);
                }
            }

            for (int i = 0; i < _releasedIndices.Count; i++)
            {
                int index = _releasedIndices[i];
                TItem item = _live[index];
                _live.Remove(index);
                _source.Release(index, item);
            }
        }

        // PORTED_RVA: 0x7f3c97c
        private bool IsCollapsed(int index)
        {
            return _layout.GetExtent(index) <= 0f;
        }

        // PORTED_RVA: 0x7f3c9a4
        private void ApplyContentExtent()
        {
            SetExtent(_viewport.Container, _layout.TotalExtent);
            float leading = 0f;
            if (TryGetFirstLiveIndex(out int index))
            {
                leading = _layout.GetOffset(index) - _layout.LeadingInset;
            }

            SetExtent(_leadingSpacer, Math.Max(0f, leading));
        }

        // PORTED_RVA: 0x7f3cacc
        private bool TryGetFirstLiveIndex(out int index)
        {
            index = int.MaxValue;
            foreach (KeyValuePair<int, TItem> pair in _live)
            {
                if (pair.Key < index)
                {
                    index = pair.Key;
                }
            }

            return index != int.MaxValue;
        }

        // PORTED_RVA: 0x7f3cbe4
        private void SetExtent(VisualElement element, float extent)
        {
            float clamped = Math.Max(0f, extent);
            if (_viewport.Axis == VirtualListAxis.Horizontal)
            {
                element.style.width = clamped;
                return;
            }

            element.style.height = clamped;
        }

        // PORTED_RVA: 0x7f3cdf4
        private void ReportAcquireFailure(int index)
        {
            if (!_isAcquireFailureReported)
            {
                _isAcquireFailureReported = true;
            }
        }

        // PORTED_RVA: 0x7f3ce0c
        private void Schedule()
        {
            if (_isScheduled)
            {
                return;
            }

            _isScheduled = true;
            _viewport.Schedule();
        }
    }
}
