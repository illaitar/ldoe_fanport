// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterController : IVirtualListItem, ITrophyRoadChapterClickHandler, IDeferredCallHandler, IDisposable
    {
        private readonly NewTrophyRoadChapterContainer _view;
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly VirtualListPool<TrophyRoadQuestBinder> _questPool;
        private readonly ControllersCollection _chapterControllers;
        private readonly List<ITrophyRoadChapterPart> _parts;
        private readonly TrophyRoadChapterHeaderController _header;
        private readonly TrophyRoadChapterStyleController _style;
        private readonly TrophyRoadChapterProgressController _progress;
        private readonly TrophyRoadChapterShowcaseController _showcase;
        private TrophyRoadChapterModel _chapter;
        private TrophyRoadChapterQuestsController _quests;
        private bool _isSubscribed;
        private bool _isRefreshPending;
        private bool _appliedChapterStarted;
        private bool _appliedChapterCompleted;
        private bool _hasAppliedCollapsed;
        private bool _appliedCollapsed;
        private int _shownPartCount;

        // PORTED_RVA: 0x4d76590
        public VisualElement Element => _view;

        // PORTED_RVA: 0x4d76598
        public TrophyRoadChapterModel Chapter => _chapter;

        // PORTED_RVA: 0x4d77d5c
        public bool HasHiddenParts => _shownPartCount < _view.StagedParts.Count + 1;

        // PORTED_RVA: 0x4d76314
        public TrophyRoadChapterController(GameManager manager, NewTrophyRoadChapterContainer view, VirtualListPool<TrophyRoadQuestBinder> questPool, TrophyRoadCellFactory cellFactory, TrophyRoadDialogModel dialogModel, VisualElement progressLayer)
        {
            _chapterControllers = new ControllersCollection();
            _parts = new List<ITrophyRoadChapterPart>();
            _shownPartCount = int.MaxValue;
            _view = view;
            _dialogModel = dialogModel;
            _questPool = questPool;
            _header = new TrophyRoadChapterHeaderController(manager, view);
            _style = new TrophyRoadChapterStyleController(manager, view);
            _progress = new TrophyRoadChapterProgressController(view, progressLayer, dialogModel.ChapterLayout);
            _showcase = new TrophyRoadChapterShowcaseController(manager, view, cellFactory);
        }

        // PORTED_RVA: 0x4d765a0
        public void Bind(TrophyRoadChapterModel chapter, bool isStaged)
        {
            CancelPendingRefresh();
            bool wasSubscribed = _isSubscribed;
            if (wasSubscribed)
            {
                Unsubscribe();
            }

            _chapter = chapter;
            _parts.Clear();
            foreach (ITrophyRoadChapterPart part in _chapter.Chapter.Parts.Values)
            {
                _parts.Add(part);
            }

            _quests = new TrophyRoadChapterQuestsController(_view, _questPool, _chapter, _parts);
            if (isStaged)
            {
                HideParts();
            }

            _chapterControllers.Create(CreateChapterControllers());
            _chapterControllers.Activate();
            _view.ClickManipulator.Handler = this;
            _view.RefreshCall.Handler = this;
            _header.Bind(_chapter);
            _style.Bind(_chapter);
            _progress.Bind(_chapter, _parts);
            _showcase.Bind(_chapter);
            if (wasSubscribed)
            {
                Subscribe();
            }

            Refresh();
            _quests.ScrollToActivePart();
        }

        // PORTED_RVA: 0x4d77258
        public void Unbind()
        {
            Unsubscribe();
            _header.Unbind();
            _style.Unbind();
            _progress.Unbind();
            _showcase.Unbind();
            _chapterControllers.Deactivate();
            _chapterControllers.Clear();
            _view.ClickManipulator.Handler = null;
            _view.ClickManipulator.Cancel();
            _view.RefreshCall.Handler = null;
            if (_quests != null)
            {
                ClearAnimationFrame();
            }

            ResetParts();
            _chapter = null;
            _quests = null;
            _parts.Clear();
            _hasAppliedCollapsed = false;
        }

        // PORTED_RVA: 0x4d77044
        public void Subscribe()
        {
            if (_isSubscribed || _chapter?.Chapter == null)
            {
                return;
            }

            _isSubscribed = true;
            _chapter.Chapter.Changed += OnChapterChanged;
            _chapter.Chapter.PremiumStateChanged += Refresh;
        }

        // PORTED_RVA: 0x4d76bc0
        public void Unsubscribe()
        {
            CancelPendingRefresh();
            if (!_isSubscribed)
            {
                return;
            }

            _isSubscribed = false;
            if (_chapter?.Chapter != null)
            {
                _chapter.Chapter.Changed -= OnChapterChanged;
                _chapter.Chapter.PremiumStateChanged -= Refresh;
            }
        }

        // PORTED_RVA: 0x4d771fc
        public void Refresh()
        {
            CancelPendingRefresh();
            if (_chapter?.Chapter == null)
            {
                return;
            }

            RefreshChapter();
            _quests.Refresh();
        }

        // PORTED_RVA: 0x4d77890
        private void OnChapterChanged()
        {
            if (_chapter?.Chapter != null && !_isRefreshPending)
            {
                _isRefreshPending = true;
                _view.RefreshCall.Request();
            }
        }

        // PORTED_RVA: 0x4d778dc
        public void OnDeferredCall(DeferredCall call)
        {
            FlushChapterRefresh();
        }

        // PORTED_RVA: 0x4d778e0
        private void FlushChapterRefresh()
        {
            if (!_isRefreshPending)
            {
                return;
            }

            _isRefreshPending = false;
            if (_chapter?.Chapter == null)
            {
                return;
            }

            bool prevStarted = _appliedChapterStarted;
            bool prevCompleted = _appliedChapterCompleted;
            bool startedChanged = prevStarted != _chapter.Chapter.Started;
            bool completedChanged = prevCompleted != _chapter.Chapter.Completed;
            RefreshChapter();
            if (!startedChanged && !completedChanged)
            {
                _quests.ApplyPresence();
            }
            else
            {
                _quests.Refresh();
            }
        }

        // PORTED_RVA: 0x4d76b98
        private void CancelPendingRefresh()
        {
            _isRefreshPending = false;
            _view.RefreshCall.Cancel();
        }

        // PORTED_RVA: 0x4d77718
        private void RefreshChapter()
        {
            _appliedChapterStarted = _chapter.Chapter.Started;
            _appliedChapterCompleted = _chapter.Chapter.Completed;
            _header.Refresh();
            _style.Refresh();
            _showcase.Refresh();
            _progress.Refresh();
            MarkCollapsedStateApplied();
        }

        // PORTED_RVA: 0x4d77ac8
        public void ApplyProgressLayout()
        {
            _progress.ApplyLayout();
        }

        // PORTED_RVA: 0x4d77ae0
        public void ApplyExpandedState()
        {
            if (_hasAppliedCollapsed && _appliedCollapsed == _chapter.IsCollapsed)
            {
                return;
            }

            _style.Refresh();
            _quests.ApplyPresence();
            _showcase.Refresh();
            _header.RefreshLockTitle();
            MarkCollapsedStateApplied();
        }

        // PORTED_RVA: 0x4d77a94
        private void MarkCollapsedStateApplied()
        {
            _hasAppliedCollapsed = true;
            _appliedCollapsed = _chapter.IsCollapsed;
        }

        // PORTED_RVA: 0x4d77c34
        public void SetAnimationFrame(float width, float questPanelOpacity)
        {
            _view.EnableInClassList("tr-chapter--animating", true);
            _view.style.width = new StyleLength(width);
            _quests.SetPanelOpacity(questPanelOpacity);
        }

        // PORTED_RVA: 0x4d773e8
        public void ClearAnimationFrame()
        {
            _view.EnableInClassList("tr-chapter--animating", false);
            _view.style.width = new StyleLength(StyleKeyword.Null);
            _quests.ClearPanelOpacity();
        }

        // PORTED_RVA: 0x4d77240
        public void ScrollToActivePart()
        {
            _quests.ScrollToActivePart();
        }

        // PORTED_RVA: 0x4d76d80
        private void HideParts()
        {
            _shownPartCount = 0;
            foreach (VisualElement stagedPart in _view.StagedParts)
            {
                stagedPart.style.display = DisplayStyle.None;
            }

            _quests?.Suspend();
        }

        // PORTED_RVA: 0x4d77dbc
        public void ShowNextPart()
        {
            if (!HasHiddenParts)
            {
                return;
            }

            int index = _shownPartCount++;
            if (index < _view.StagedParts.Count)
            {
                _view.StagedParts[index].style.display = StyleKeyword.Null;
                return;
            }

            if (_quests != null)
            {
                _quests.Resume();
                _quests.ScrollToActivePart();
            }
        }

        // PORTED_RVA: 0x4d77f24
        public void ShowAllParts()
        {
            while (HasHiddenParts)
            {
                ShowNextPart();
            }
        }

        // PORTED_RVA: 0x4d774fc
        private void ResetParts()
        {
            if (!HasHiddenParts)
            {
                return;
            }

            _shownPartCount = int.MaxValue;
            foreach (VisualElement stagedPart in _view.StagedParts)
            {
                stagedPart.style.display = StyleKeyword.Null;
            }
        }

        // PORTED_RVA: 0x4d77f4c
        public void OnChapterClicked()
        {
            _dialogModel.SelectChapterByClick(_chapter.Chapter);
        }

        // PORTED_RVA: 0x4d77f74
        public void Dispose()
        {
            Unbind();
            _showcase.Dispose();
        }

        // PORTED_RVA: 0x4d76f9c
        private IEnumerable<IController> CreateChapterControllers()
        {
            yield return _quests;
        }
    }
}
