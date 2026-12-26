// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualListPool`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs
{
    public abstract class VirtualListPool<TItem> where TItem : class, IVirtualListItem, IDisposable
    {
        private readonly Stack<TItem> _free = new Stack<TItem>();

        // PORTED_RVA: 0x7f3b468
        public int FreeCount => _free.Count;

        // PORTED_RVA: 0x7f3b480
        // PORTED_RVA: 0x7f3b488
        public int CreatedCount { get; private set; }

        // PORTED_RVA: 0x7f3b490
        public TItem Acquire()
        {
            return _free.Count > 0 ? _free.Pop() : CreateCounted();
        }

        // PORTED_RVA: 0x7f3b4ec
        public bool Prewarm(IVirtualListWarmer<TItem> warmer = null)
        {
            TItem item = CreateCounted();
            if (warmer != null)
            {
                warmer.Warm(item);
            }

            Release(item);
            return true;
        }

        // PORTED_RVA: 0x7f3b5e0
        public void Release(TItem item)
        {
            if (item == null)
            {
                return;
            }

            if (item.Element != null && item.Element.parent != null)
            {
                item.Element.RemoveFromHierarchy();
            }

            _free.Push(item);
        }

        // PORTED_RVA: 0x7f3b6c4
        public virtual void Dispose()
        {
            while (_free.Count > 0)
            {
                TItem item = _free.Pop();
                if (item.Element != null && item.Element.parent != null)
                {
                    item.Element.RemoveFromHierarchy();
                }

                item.Dispose();
            }
        }

        protected abstract TItem Create();

        // PORTED_RVA: 0x7f3b878
        private TItem CreateCounted()
        {
            CreatedCount++;
            return Create();
        }

        // PORTED_RVA: 0x7f3b8a8
        protected VirtualListPool()
        {
        }
    }
}
