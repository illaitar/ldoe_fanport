// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterListController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterListController : IController, IFrameTickHandler, IVirtualListSource<TrophyRoadChapterController>, IVirtualListWarmer<TrophyRoadQuestBinder>
    {
        private const int ChapterOverscan = 1;

        private readonly GameManager _manager;
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly List<ITrophyRoadChapterPart> _prewarmParts;
        private readonly List<int> _expandedRowCounts;
        private readonly List<int> _revealIndices;
        private TrophyRoadQuestPool _questPool;
        private TrophyRoadChapterPool _chapterPool;
        private ScrollViewViewport _viewport;
        private VirtualList<TrophyRoadChapterController> _list;
        private bool _isActive;
        private int _prewarmPartIndex;
        private int _questPrewarmStride;

        // PORTED_RVA: 0x4d9b40c
        private IReadOnlyCollection<TrophyRoadChapterController> LiveChapters
            => _list != null ? _list.LiveItems : Array.Empty<TrophyRoadChapterController>();

        // PORTED_RVA: 0x4d9b2c8
        public TrophyRoadChapterListController(GameManager manager, TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _prewarmParts = new List<ITrophyRoadChapterPart>();
            _expandedRowCounts = new List<int>();
            _revealIndices = new List<int>();
            _manager = manager;
            _dialogModel = dialogModel;
            _view = view;
        }

        // PORTED_RVA: 0x4d9b4d0
        public void Activate()
        {
            _isActive = true;
            TrophyRoadCellFactory cellFactory = new TrophyRoadCellFactory(_manager, _view.CellTemplate, _view.CellParts);
            _questPool = new TrophyRoadQuestPool(_manager, _view, cellFactory);
            _chapterPool = new TrophyRoadChapterPool(_manager, _view, _questPool, _dialogModel, cellFactory);
            if (_view.ContentViewport == null)
            {
                return;
            }

            _view.PrewarmTick.Handler = this;
            _view.ChapterRevealTick.Handler = this;
            _viewport = _view.ChapterViewport;
            _list = new VirtualList<TrophyRoadChapterController>(
                _viewport,
                _dialogModel.ChapterLayout,
                this,
                _view.ChapterListSpacer,
                ChapterOverscan,
                1);
            _view.ChapterProgress?.BringToFront();
        }

        // PORTED_RVA: 0x4d9b7d4
        public void Deactivate()
        {
            _isActive = false;
            StopViewPrewarm();
            _view.PrewarmTick.Handler = null;
            _view.ChapterRevealTick.Stop();
            _view.ChapterRevealTick.Handler = null;
            _revealIndices.Clear();
            _list?.Dispose();
            _chapterPool?.Dispose();
            _questPool?.Dispose();
            _list = null;
            _viewport = null;
            _chapterPool = null;
            _questPool = null;
        }

        // PORTED_RVA: 0x4d9b9a4
        public void Update()
        {
            _list?.Update();
        }

        // PORTED_RVA: 0x4d9b9fc
        public void ReleaseAll()
        {
            _list?.ReleaseAll();
        }

        // PORTED_RVA: 0x4d9ba54
        public void RefreshChapters()
        {
            foreach (TrophyRoadChapterController liveChapter in LiveChapters)
            {
                liveChapter.Refresh();
            }
        }

        // PORTED_RVA: 0x4d9bd00
        public void ApplyFrames()
        {
            foreach (TrophyRoadChapterController liveChapter in LiveChapters)
            {
                TrophyRoadChapterModel chapter = liveChapter.Chapter;
                if (chapter != null)
                {
                    if (!chapter.IsAnimating)
                    {
                        liveChapter.ClearAnimationFrame();
                    }
                    else
                    {
                        liveChapter.SetAnimationFrame(chapter.Width, GetQuestPanelOpacity(chapter.Width));
                    }

                    liveChapter.ApplyExpandedState();
                    liveChapter.ApplyProgressLayout();
                }
            }
        }

        // PORTED_RVA: 0x4d9c070
        public void StartViewPrewarm()
        {
            if (_list == null || _view.ContentViewport == null)
            {
                return;
            }

            CollectPrewarmParts();
            _prewarmPartIndex = 0;
            _view.PrewarmTick.Start();
        }

        // PORTED_RVA: 0x4d9c67c
        public void OnFrameTick(FrameTick tick, TimerState state)
        {
            if (tick == _view.ChapterRevealTick)
            {
                OnRevealTick();
            }
            else
            {
                OnPrewarmTick();
            }
        }

        // PORTED_RVA: 0x4d9c9ec
        public void ScrollToActivePart(int index)
        {
            if (_list != null && _list.TryGetItem(index, out TrophyRoadChapterController chapter))
            {
                chapter.ScrollToActivePart();
            }
        }

        // PORTED_RVA: 0x4d9c03c
        private static float GetQuestPanelOpacity(float width)
        {
            float t = (width - 526f) / 706f;
            if (t > 1f)
            {
                t = 1f;
            }

            return t < 0f ? 0f : t;
        }

        // PORTED_RVA: 0x4d9c6a0
        private void OnRevealTick()
        {
            if (_list == null)
            {
                _revealIndices.Clear();
            }
            else
            {
                for (int i = _revealIndices.Count - 1; i >= 0; i--)
                {
                    int index = _revealIndices[i];
                    if (!_list.TryGetItem(index, out TrophyRoadChapterController chapter) || !chapter.HasHiddenParts)
                    {
                        _revealIndices.RemoveAt(i);
                    }
                    else if (IsOnScreen(index))
                    {
                        chapter.ShowAllParts();
                        _revealIndices.RemoveAt(i);
                    }
                }

                if (_revealIndices.Count > 0 && _list.TryGetItem(_revealIndices[0], out TrophyRoadChapterController firstChapter))
                {
                    firstChapter.ShowNextPart();
                    if (!firstChapter.HasHiddenParts)
                    {
                        _revealIndices.RemoveAt(0);
                    }
                }
            }

            if (_revealIndices.Count == 0)
            {
                _view.ChapterRevealTick.Stop();
            }
        }

        // PORTED_RVA: 0x4d9ca6c
        private bool IsOnScreen(int index)
        {
            if (_viewport == null)
            {
                return true;
            }

            if (!_dialogModel.ChapterLayout.TryGetRange(_viewport.Offset, _viewport.Extent, 0, out int first, out int last))
            {
                return true;
            }

            return index >= first && index <= last;
        }

        // PORTED_RVA: 0x4d9b91c
        private void StopViewPrewarm()
        {
            _view.PrewarmTick.Stop();
            _prewarmParts.Clear();
        }

        // PORTED_RVA: 0x4d9c8b8
        private void OnPrewarmTick()
        {
            if (_list != null)
            {
                if (_list.HasPendingItems || _dialogModel.IsChaptersAnimating.Value)
                {
                    return;
                }

                float extent = _viewport.Extent;
                if (float.IsNaN(extent) || float.IsInfinity(extent) || extent <= 0f)
                {
                    return;
                }

                bool didWork = _chapterPool.CreatedCount < GetChapterPrewarmTarget(extent)
                    ? _chapterPool.Prewarm()
                    : TryPrewarmQuest(GetQuestPrewarmTarget(extent));
                if (didWork)
                {
                    return;
                }
            }

            StopViewPrewarm();
        }

        // PORTED_RVA: 0x4d9cf90
        private bool TryPrewarmQuest(int target)
        {
            int remaining = target - _questPool.CreatedCount;
            if (remaining < 1)
            {
                return false;
            }

            _questPrewarmStride = _prewarmPartIndex + remaining;
            return _questPool.Prewarm(this);
        }

        // PORTED_RVA: 0x4d9cb18
        private int GetChapterPrewarmTarget(float extent)
        {
            int windowCount = GetWindowCount(extent, 526f, ChapterOverscan);
            int total = _dialogModel.SectionChapters.Count;
            return windowCount <= total ? windowCount : total;
        }

        // PORTED_RVA: 0x4d9cb90
        private int GetQuestPrewarmTarget(float extent)
        {
            int maxRows = GetWindowCount(500f, 94f, TrophyRoadChapterQuestsController.Overscan);
            _expandedRowCounts.Clear();
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                if (!chapter.IsCollapsedByState)
                {
                    int count = chapter.Chapter.Parts.Count;
                    _expandedRowCounts.Add(count <= maxRows ? count : maxRows);
                }
            }

            _expandedRowCounts.Sort();
            int windowCount = GetWindowCount(extent, 1232f, ChapterOverscan);
            int countToTake = windowCount <= _expandedRowCounts.Count ? windowCount : _expandedRowCounts.Count;
            int sum = 0;
            for (int i = _expandedRowCounts.Count - countToTake; i < _expandedRowCounts.Count; i++)
            {
                sum += _expandedRowCounts[i];
            }

            return sum;
        }

        // PORTED_RVA: 0x4d9d020
        private static int GetWindowCount(float extent, float pitch, int overscan)
        {
            return (int)Math.Ceiling(extent / pitch) + overscan * 2;
        }

        // PORTED_RVA: 0x4d9c0c4
        private void CollectPrewarmParts()
        {
            _prewarmParts.Clear();
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                if (!chapter.IsCollapsedByState)
                {
                    foreach (ITrophyRoadChapterPart part in chapter.Chapter.Parts.Values)
                    {
                        _prewarmParts.Add(part);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d9d0a4
        public void Warm(TrophyRoadQuestBinder binder)
        {
            if (_prewarmParts.Count == 0)
            {
                return;
            }

            int start = _prewarmPartIndex;
            int index = start % _prewarmParts.Count;
            _prewarmPartIndex = start + 1;
            WarmQuestPart(binder, index);
            for (int i = start + _questPrewarmStride; i < _prewarmParts.Count; i += _questPrewarmStride)
            {
                WarmQuestPart(binder, i);
            }
        }

        // PORTED_RVA: 0x4d9d150
        private void WarmQuestPart(TrophyRoadQuestBinder binder, int index)
        {
            binder.Bind(_prewarmParts[index], index);
            binder.Unbind();
        }

        // PORTED_RVA: 0x4d9d1d8
        public TrophyRoadChapterController Acquire(int index)
        {
            TrophyRoadChapterModel chapter = _dialogModel.SectionChapters[index];
            TrophyRoadChapterController controller = _chapterPool.Acquire();
            if (controller == null)
            {
                return null;
            }

            bool onScreen = IsOnScreen(index);
            controller.Bind(chapter, !onScreen);
            if (_isActive)
            {
                controller.Subscribe();
            }

            if (!onScreen)
            {
                _revealIndices.Add(index);
                _view.ChapterRevealTick.Start();
            }

            return controller;
        }

        // PORTED_RVA: 0x4d9d340
        public void Release(int index, TrophyRoadChapterController binder)
        {
            _revealIndices.Remove(index);
            if (binder != null)
            {
                binder.Unbind();
                _chapterPool.Release(binder);
            }
        }
    }
}
