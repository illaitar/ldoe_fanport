// PORTED_CLASS: Assets.Core.Game.Dialogs.TemplateViewPool`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public abstract class TemplateViewPool<TItem, TView> : VirtualListPool<TItem>
        where TItem : class, IVirtualListItem, IDisposable
        where TView : VisualElement
    {
        private readonly VisualTreeAsset _template;
        private readonly Stack<TView> _stock;
        private readonly List<TView> _views;
        private readonly VisualElement _cloneHost;

        // PORTED_RVA: 0x7bcc714
        protected TemplateViewPool(VisualTreeAsset template, Stack<TView> stock)
        {
            _views = new List<TView>();
            _cloneHost = new VisualElement();
            _template = template;
            _stock = stock;
        }

        // PORTED_RVA: 0x7bcc808
        public override void Dispose()
        {
            base.Dispose();
            for (int i = _views.Count - 1; i >= 0; i--)
            {
                TView val = _views[i];
                val.RemoveFromHierarchy();
                _stock.Push(val);
            }

            _views.Clear();
        }

        // PORTED_RVA: 0x7bcc8e4
        protected sealed override TItem Create()
        {
            TView val = _stock.Count > 0 ? _stock.Pop() : CloneView();
            if (val == null)
            {
                return null;
            }

            _views.Add(val);
            return CreateItem(val);
        }

        protected abstract void BuildView(TView view);

        protected abstract TItem CreateItem(TView view);

        // PORTED_RVA: 0x7bcc9cc
        private TView CloneView()
        {
            int childCount = _cloneHost.childCount;
            _template.CloneTree(_cloneHost);
            if (_cloneHost.childCount <= childCount)
            {
                return null;
            }

            TView val = _cloneHost[childCount] as TView;
            if (val != null)
            {
                val.RemoveFromHierarchy();
                BuildView(val);
            }

            return val;
        }
    }
}
