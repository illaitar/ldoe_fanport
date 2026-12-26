// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopBlocksController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopBlocksController : IController, IFrameTickHandler, IScrollViewGlideHandler, IVirtualListSource<EndGameShopBlockController>
    {
        private const int BlockOverscan = 1;

        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;
        private VisualElement _scrollParent;
        private readonly List<ValueTuple<EndGameShopBlockDescription, string, EndGameShopCategoryDescription>> _entries = new List<ValueTuple<EndGameShopBlockDescription, string, EndGameShopCategoryDescription>>();
        private readonly List<ValueTuple<EndGameShopCategoryDescription, int>> _categoryStarts = new List<ValueTuple<EndGameShopCategoryDescription, int>>();
        private readonly Dictionary<string, EndGameShopBlockPool> _pools = new Dictionary<string, EndGameShopBlockPool>();
        private readonly VirtualListLayout _layout = new VirtualListLayout();
        private readonly List<float> _extents = new List<float>();
        private readonly List<ValueTuple<string, int>> _templateCounts = new List<ValueTuple<string, int>>();
        private readonly EndGameShopSpritePrewarm _spritePrewarm;
        private readonly EndGameShopSlotPayments _payments;
        private readonly EndGameShopModelPrewarm _modelPrewarm;
        private readonly Func<int, ValueTuple<float, float>> _blockRange;
        private VirtualList<EndGameShopBlockController> _list;
        private bool _selectingFromScroll;
        private Vector2 _layoutPadding;
        private bool _isAppearing;
        private int _appearFirstIndex;
        private float _appearStartTime;
        private bool _isCollectingSprites;
        private IVisualElementScheduledItem _modelPrewarmTick;
        private float _lastScrollOffset;
        private readonly List<float> _bridgeExtents = new List<float>();
        private bool _isBridged;
        private bool _isRebasing;

        // PORTED_RVA: 0x4d5de18
        public EndGameShopBlocksController(GameManager manager, EndGameShopDialogModel model, NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
            _spritePrewarm = new EndGameShopSpritePrewarm(manager);
            _payments = new EndGameShopSlotPayments(manager);
            _modelPrewarm = new EndGameShopModelPrewarm(manager, model, view, _payments);
            _blockRange = GetBlockRange;
        }

        // PORTED_RVA: 0x4d5e198
        public void Activate()
        {
            if (_view.BlocksViewport == null)
            {
                return;
            }

            _view.Scroll.scrollOffset = Vector2.zero;
            CollectEntries();
            RebuildLayout();

            _isCollectingSprites = false;
            _appearFirstIndex = -1;
            _isAppearing = _entries.Count > 0;

            _list = new VirtualList<EndGameShopBlockController>(_view.BlocksViewport, _layout, this, _view.BlockListSpacer, BlockOverscan, 1);

            _model.CategorySelection.Selected += OnCategorySelected;
            _view.Scroll.horizontalScroller.valueChanged += OnScrollChanged;
            _view.Scroll.contentViewport.RegisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
            _view.Scroll.RegisterCallback<PointerDownEvent>(OnScrollPointerDown, TrickleDown.TrickleDown);

            _scrollParent = _view.Scroll.parent;
            if (_scrollParent != null)
            {
                _scrollParent.RegisterCallback<PointerDownEvent>(OnBeforeScrollPointerDown, TrickleDown.TrickleDown);
            }

            _list.Update();

            _view.BlocksGlide.Handler = this;
            _view.PrewarmTick.Handler = this;
            _view.PrewarmTick.Start();
            _modelPrewarm.Start(GetPrewarmBlocks());

            _lastScrollOffset = float.NaN;
            if (_modelPrewarmTick == null)
            {
                _modelPrewarmTick = _view.Scroll.schedule.Execute(OnModelPrewarmTick).Every(0);
            }

            _modelPrewarmTick.Resume();
        }

        // PORTED_RVA: 0x4d5f0ac
        public void Deactivate()
        {
            if (_list == null)
            {
                return;
            }

            _model.CategorySelection.Selected -= OnCategorySelected;
            _view.Scroll.horizontalScroller.valueChanged -= OnScrollChanged;
            _view.Scroll.contentViewport.UnregisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
            _view.Scroll.UnregisterCallback<PointerDownEvent>(OnScrollPointerDown, TrickleDown.TrickleDown);

            if (_scrollParent != null)
            {
                _scrollParent.UnregisterCallback<PointerDownEvent>(OnBeforeScrollPointerDown, TrickleDown.TrickleDown);
            }

            _scrollParent = null;
            _view.PrewarmTick.Stop();
            _view.PrewarmTick.Handler = null;
            _spritePrewarm.Cancel();
            _modelPrewarmTick?.Pause();
            _modelPrewarm.Stop();
            _view.BlocksGlide.Stop();
            _view.BlocksGlide.Handler = null;

            _isAppearing = false;
            _isBridged = false;
            _list.Dispose();
            _list = null;

            foreach (EndGameShopBlockPool pool in _pools.Values)
            {
                pool.Dispose();
            }

            _view.RigPool.DestroyRigs();
            _payments.Dispose();
            _pools.Clear();
            _entries.Clear();
            _categoryStarts.Clear();
            _templateCounts.Clear();
        }

        // PORTED_RVA: 0x4d5f6b0
        public void OnFrameTick(FrameTick tick, TimerState state)
        {
            bool busy = _isAppearing && (_appearFirstIndex < 0 || _list.HasPendingItems);
            if (!busy && !_isAppearing && _list.HasPendingItems)
            {
                busy = true;
            }

            if (busy || _list.HasPendingItems || _view.BlocksGlide.IsRunning)
            {
                return;
            }

            foreach (EndGameShopBlockController item in _list.LiveItems)
            {
                if (item.IsAppearing)
                {
                    return;
                }
            }

            float viewportExtent = _view.BlocksViewport.Extent;
            if (!float.IsFinite(viewportExtent) || viewportExtent <= 0f)
            {
                return;
            }

            foreach ((string template, int count) in _templateCounts)
            {
                EndGameShopBlockPool pool = _pools[template];
                int targetCount = Math.Min(count, (int)Math.Ceiling(viewportExtent / EndGameShopViewNames.PatternWidths[template]) + 3);
                if (pool.CreatedCount < targetCount)
                {
                    if (!pool.Prewarm())
                    {
                        tick.Stop();
                    }

                    return;
                }
            }

            if (!_isCollectingSprites)
            {
                _isCollectingSprites = true;
                _spritePrewarm.Start(_model);
            }

            if (!_spritePrewarm.CollectNext(_model))
            {
                tick.Stop();
            }
        }

        // PORTED_RVA: 0x4d5fce0
        public EndGameShopBlockController Acquire(int index)
        {
            (EndGameShopBlockDescription block, string template, EndGameShopCategoryDescription titleCategory) = _entries[index];
            EndGameShopBlockController item = _pools[template].Acquire();
            item.Bind(block, titleCategory, GetMarginLeft(index));
            if (IsAppearingOnScreen(index))
            {
                item.PlayAppear(GetAppearDelayMs(index));
            }

            return item;
        }

        // PORTED_RVA: 0x4d60014
        public void Release(int index, EndGameShopBlockController item)
        {
            item.Unbind();
            string template = _entries[index].Item2;
            _pools[template].Release(item);
        }

        // PORTED_RVA: 0x4d5fea8
        private bool IsAppearingOnScreen(int index)
        {
            if (!_isAppearing)
            {
                return false;
            }

            ScrollViewViewport viewport = _view.BlocksViewport;
            float viewportExtent = viewport.Extent;
            if (!float.IsFinite(viewportExtent) || viewportExtent <= 0f)
            {
                return false;
            }

            float blockStart = GetBlockStart(index);
            float blockOffset = _layout.GetOffset(index);
            float blockExtent = _layout.GetExtent(index);
            float viewportOffset = viewport.Offset;
            if (viewportOffset + viewportExtent <= blockStart || blockOffset + blockExtent <= viewportOffset)
            {
                return false;
            }

            if (_appearFirstIndex < 0)
            {
                _appearFirstIndex = index;
                _appearStartTime = Time.unscaledTime;
            }

            return true;
        }

        // PORTED_RVA: 0x4d5ffb4
        private float GetAppearDelayMs(int index)
        {
            float delay = (index - _appearFirstIndex) * EndGameShopViewNames.AppearBlockDelayMs - (Time.unscaledTime - _appearStartTime) * 1000f;
            return delay >= 0f ? delay : 0f;
        }

        // PORTED_RVA: 0x4d5e7f0
        private void CollectEntries()
        {
            foreach (EndGameShopCategoryDescription category in _model.ShopDescription.Categories.Values)
            {
                EndGameShopCategoryDescription pendingTitle = category;
                foreach (EndGameShopBlockDescription block in category.Blocks)
                {
                    string template = block.Prefab.Replace(EndGameShopViewNames.PatternPrefabPrefix, EndGameShopViewNames.PatternTemplatePrefix);
                    if (!_pools.ContainsKey(template) && !TryCreatePool(template))
                    {
                        continue;
                    }

                    if (pendingTitle != null)
                    {
                        _categoryStarts.Add((category, _entries.Count));
                    }

                    _entries.Add((block, template, pendingTitle));
                    AddTemplateCount(template);
                    pendingTitle = null;
                }
            }
        }

        // PORTED_RVA: 0x4d60390
        private void AddTemplateCount(string template)
        {
            int index = _templateCounts.FindIndex(item => item.Item1 == template);
            if (index < 0)
            {
                _templateCounts.Add((template, 1));
            }
            else
            {
                _templateCounts[index] = (template, _templateCounts[index].Item2 + 1);
            }
        }

        // PORTED_RVA: 0x4d6012c
        private bool TryCreatePool(string template)
        {
            VisualTreeAsset asset = _view.FindTemplate(template);
            if (asset == null || !EndGameShopViewNames.PatternWidths.ContainsKey(template))
            {
                return false;
            }

            if (!_view.BlockStocks.TryGetValue(template, out Stack<VisualElement> stock))
            {
                stock = new Stack<VisualElement>();
                _view.BlockStocks[template] = stock;
            }

            _pools[template] = new EndGameShopBlockPool(_manager, _model, asset, stock, _view.Scroll.contentViewport, _view.RigPool, _payments);
            return true;
        }

        // PORTED_RVA: 0x4d5ed00
        private void RebuildLayout()
        {
            IResolvedStyle style = _view.Blocks.resolvedStyle;
            _layoutPadding = new Vector2(style.paddingLeft, style.paddingRight);
            _extents.Clear();

            for (int i = 0; i < _entries.Count; i++)
            {
                float marginLeft = GetMarginLeft(i);
                float patternWidth = EndGameShopViewNames.PatternWidths[_entries[i].Item2];
                _extents.Add(marginLeft + patternWidth + EndGameShopViewNames.PatternMarginRight);
            }

            if (_extents.Count > 0)
            {
                int last = _extents.Count - 1;
                _extents[last] += _layoutPadding.y;
            }

            _layout.Rebuild(_layoutPadding.x, _extents);
        }

        // PORTED_RVA: 0x4d605a8
        private void OnViewportGeometryChanged(GeometryChangedEvent evt)
        {
            IResolvedStyle style = _view.Blocks.resolvedStyle;
            Vector2 padding = new Vector2(style.paddingLeft, style.paddingRight);
            if ((padding - _layoutPadding).sqrMagnitude < 1e-10f)
            {
                return;
            }

            _view.BlocksGlide.Stop();
            Unbridge();
            RebuildLayout();
            _list.Update();
        }

        // PORTED_RVA: 0x4d5fe20
        private float GetMarginLeft(int index)
        {
            if (index == 0)
            {
                return 0f;
            }

            return _entries[index].Item3 != null ? EndGameShopViewNames.CategoriesSpacing : EndGameShopViewNames.BlocksSpacing;
        }

        // PORTED_RVA: 0x4d600e4
        private float GetBlockStart(int index)
        {
            return _layout.GetOffset(index) + GetMarginLeft(index);
        }

        // PORTED_RVA: 0x4d60900
        private ValueTuple<float, float> GetBlockRange(int index)
        {
            if (_layout.GetExtent(index) <= 0f)
            {
                return (float.MaxValue, float.MaxValue);
            }

            return (GetBlockStart(index), _layout.GetOffset(index) + _layout.GetExtent(index));
        }

        // PORTED_RVA: 0x4d5f038
        private IEnumerable<ValueTuple<EndGameShopBlockDescription, string>> GetPrewarmBlocks()
        {
            foreach ((EndGameShopBlockDescription block, string template, EndGameShopCategoryDescription _) in _entries)
            {
                yield return (block, template);
            }
        }

        // PORTED_RVA: 0x4d609e4
        private void OnModelPrewarmTick()
        {
            ScrollViewViewport viewport = _view.BlocksViewport;
            float extent = viewport.Extent;
            if (!float.IsFinite(extent) || extent <= 0f)
            {
                return;
            }

            float offset = viewport.Offset;
            bool canBuild;
            if (_view.BlocksGlide.IsRunning)
            {
                _lastScrollOffset = offset;
                offset = _view.BlocksGlide.Target;
                canBuild = true;
            }
            else
            {
                canBuild = !float.IsFinite(_lastScrollOffset) || Mathf.Approximately(_lastScrollOffset, offset);
                _lastScrollOffset = offset;
            }

            _modelPrewarm.Tick(_blockRange, offset, offset + extent, canBuild);
        }

        // PORTED_RVA: 0x4d60b34
        private void OnCategorySelected(Selection<EndGameShopCategoryDescription> self, EndGameShopCategoryDescription oldItem, EndGameShopCategoryDescription newItem)
        {
            if (_selectingFromScroll || newItem == null)
            {
                return;
            }

            int startIndex = _categoryStarts.FindIndex(item => item.Item1 == newItem);
            if (startIndex < 0)
            {
                return;
            }

            ScrollViewInertia.Stop(_view.Scroll);
            _view.BlocksGlide.Stop();
            Unbridge();

            float target = GetCategoryTarget(_categoryStarts[startIndex].Item2);
            TryBridge(ref target);
            _view.BlocksGlide.TryStart(target);
        }

        // PORTED_RVA: 0x4d60cd0
        private float GetCategoryTarget(int blockIndex)
        {
            float blockStart = GetBlockStart(blockIndex);
            float leadingInset = _layout.LeadingInset;
            float highValue = Math.Max(0f, _view.Scroll.horizontalScroller.highValue);
            return Mathf.Clamp(blockStart - leadingInset, 0f, highValue);
        }

        // PORTED_RVA: 0x4d60d44
        private void TryBridge(ref float target)
        {
            ScrollViewViewport viewport = _view.BlocksViewport;
            float offset = viewport.Offset;
            float extent = viewport.Extent;
            if (!float.IsFinite(offset) || !float.IsFinite(extent) || extent <= 0f || Math.Abs(target - offset) <= extent)
            {
                return;
            }

            if (!_layout.TryGetRange(offset, extent, 0, out int currentFirst, out int currentLast) ||
                !_layout.TryGetRange(target, extent, 0, out int targetFirst, out int targetLast))
            {
                return;
            }

            bool forward = target > offset;
            int bridgeStart = forward ? currentLast + 1 : targetLast + 1;
            int bridgeEnd = forward ? targetFirst - 1 : currentFirst - 1;
            if (bridgeStart > bridgeEnd || bridgeEnd >= _extents.Count - 1)
            {
                return;
            }

            _bridgeExtents.Clear();
            _bridgeExtents.AddRange(_extents);
            float collapsed = 0f;
            for (int i = bridgeStart; i <= bridgeEnd; i++)
            {
                collapsed += _bridgeExtents[i];
                _bridgeExtents[i] = 0f;
            }

            int lastIndex = _bridgeExtents.Count - 1;
            _bridgeExtents[lastIndex] += collapsed;
            _layout.Rebuild(_layoutPadding.x, _bridgeExtents);
            _isBridged = true;

            if (forward)
            {
                target -= collapsed;
            }
            else
            {
                SetScrollOffset(offset - collapsed);
            }

            _list.Update();
        }

        // PORTED_RVA: 0x4d60750
        private void Unbridge()
        {
            if (!_isBridged)
            {
                return;
            }

            _isBridged = false;
            ScrollViewViewport viewport = _view.BlocksViewport;
            float offset = viewport.Offset;
            float extent = viewport.Extent;

            int anchorIndex = -1;
            float anchorOffset = 0f;
            if (float.IsFinite(offset) && float.IsFinite(extent) && extent > 0f &&
                _layout.TryGetRange(offset + extent * 0.5f, 1f, 0, out int first, out int last))
            {
                anchorIndex = first;
                if (last >= 0)
                {
                    anchorOffset = _layout.GetOffset(first);
                }
            }

            _layout.Rebuild(_layoutPadding.x, _extents);
            if (anchorIndex >= 0)
            {
                float maxScroll = Math.Max(0f, _view.Scroll.horizontalScroller.highValue);
                float nextOffset = offset + _layout.GetOffset(anchorIndex) - anchorOffset;
                SetScrollOffset(Mathf.Clamp(nextOffset, 0f, maxScroll));
            }

            _list.Update();
        }

        // PORTED_RVA: 0x4d61008
        private void SetScrollOffset(float offset)
        {
            _isRebasing = true;
            Vector2 current = _view.Scroll.scrollOffset;
            _view.Scroll.scrollOffset = new Vector2(offset, current.y);
            _isRebasing = false;
        }

        // PORTED_RVA: 0x4d610c8
        private void OnScrollChanged(float offset)
        {
            if (_isRebasing || _view.BlocksGlide.IsRunning || _categoryStarts.Count == 0)
            {
                return;
            }

            Scroller scroller = _view.Scroll.horizontalScroller;
            EndGameShopCategoryDescription selected = _categoryStarts[0].Item1;
            if (offset >= scroller.highValue - 1f)
            {
                selected = _categoryStarts[_categoryStarts.Count - 1].Item1;
            }
            else
            {
                float focusX = offset + _view.Scroll.contentViewport.layout.width * EndGameShopViewNames.CategorySwitchViewportShare;
                foreach ((EndGameShopCategoryDescription category, int blockIndex) in _categoryStarts)
                {
                    if (GetBlockStart(blockIndex) > focusX)
                    {
                        break;
                    }

                    selected = category;
                }
            }

            if (_model.CategorySelection.Item == selected)
            {
                return;
            }

            _selectingFromScroll = true;
            _model.CategorySelection.Item = selected;
            _selectingFromScroll = false;
        }

        // PORTED_RVA: 0x4d6137c
        private void OnBeforeScrollPointerDown(PointerDownEvent evt)
        {
            ScrollViewInertia.StopIfLooksStill(_view.Scroll, EndGameShopViewNames.CardTapMaxScrollSpeed);
        }

        // PORTED_RVA: 0x4d613a4
        private void OnScrollPointerDown(PointerDownEvent evt)
        {
            if (!_view.BlocksGlide.IsRunning)
            {
                return;
            }

            _view.BlocksGlide.Stop();
            Unbridge();
            OnScrollChanged(_view.Scroll.scrollOffset.x);
        }

        // PORTED_RVA: 0x4d61418
        public void OnGlideCompleted()
        {
            Unbridge();
        }

        // PORTED_RVA: 0x4d613e0
        public void OnGlideCanceled()
        {
            Unbridge();
            OnScrollChanged(_view.Scroll.scrollOffset.x);
        }
    }
}
