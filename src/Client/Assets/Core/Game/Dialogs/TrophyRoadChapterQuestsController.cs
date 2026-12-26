// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterQuestsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterQuestsController : IController, IDeferredCallHandler, IVirtualListSource<TrophyRoadQuestBinder>
    {
        private const string HideTerm = "tr_window_hide_label";
        private const string MoreTerm = "premium_battle_pass_questlist_button_more";
        public const int Overscan = 1;
        private const int ScrollAttempts = 4;
        private const float ScrollEpsilon = 0.5f;
        private static readonly IReadOnlyCollection<TrophyRoadQuestBinder> NoQuests;

        private readonly NewTrophyRoadChapterContainer _view;
        private readonly VirtualListPool<TrophyRoadQuestBinder> _questPool;
        private readonly VisualElement _questPanel;
        private readonly List<float> _questExtents;
        private readonly VirtualListLayout _questLayout;
        private readonly TrophyRoadChapterModel _chapter;
        private readonly IReadOnlyList<ITrophyRoadChapterPart> _parts;
        private ScrollViewViewport _questViewport;
        private VirtualList<TrophyRoadQuestBinder> _questList;
        private bool _isActive;
        private int _scrollAttemptsLeft;
        private bool _hasLayout;
        private float _leadingInset;
        private bool _needsListUpdate;
        private bool _isLayoutPending;
        private bool _isSuspended;

        // PORTED_RVA: 0x4d9ee34
        private IReadOnlyCollection<TrophyRoadQuestBinder> LiveQuests
            => _questList != null ? _questList.LiveItems : NoQuests;

        // PORTED_RVA: 0x4da0808
        static TrophyRoadChapterQuestsController()
        {
            NoQuests = Array.Empty<TrophyRoadQuestBinder>();
        }

        // PORTED_RVA: 0x4d9ecf4
        public TrophyRoadChapterQuestsController(NewTrophyRoadChapterContainer view, VirtualListPool<TrophyRoadQuestBinder> questPool, TrophyRoadChapterModel chapter, IReadOnlyList<ITrophyRoadChapterPart> parts)
        {
            _questExtents = new List<float>();
            _questLayout = new VirtualListLayout();
            _view = view;
            _questPool = questPool;
            _chapter = chapter;
            _parts = parts;
            _questPanel = _view.QuestPanel;
        }

        // PORTED_RVA: 0x4d9eebc
        public void Activate()
        {
            _isActive = true;
            _view.RefreshCall.Handler = this;
            _chapter.Chapter.Changed += OnQuestExtentsChanged;
            if (_view.QuestList == null)
            {
                return;
            }

            _view.QuestLayoutCall.Handler = this;
            _view.QuestScrollCall.Handler = this;
            _questViewport = _view.QuestViewport;
            _questList = new VirtualList<TrophyRoadQuestBinder>(_questViewport, _questLayout, this, _view.QuestListSpacer, Overscan, 1);
            if (_isSuspended)
            {
                _questViewport.Handler = null;
            }
        }

        // PORTED_RVA: 0x4d9f0c8
        public void Deactivate()
        {
            _isActive = false;
            CancelPendingLayout();
            CancelPendingScroll();
            _view.RefreshCall.Handler = null;
            if (_view.QuestLayoutCall != null)
            {
                _view.QuestLayoutCall.Handler = null;
            }
            if (_view.QuestScrollCall != null)
            {
                _view.QuestScrollCall.Handler = null;
            }

            _chapter.Chapter.Changed -= OnQuestExtentsChanged;
            _questList?.Dispose();
            _questList = null;
            _questViewport = null;
        }

        // PORTED_RVA: 0x4d9f29c
        public void OnDeferredCall(DeferredCall call)
        {
            if (call == _view.QuestScrollCall)
            {
                ScrollToActivePartNow();
            }
            else
            {
                FlushLayout();
            }
        }

        // PORTED_RVA: 0x4d9f4fc
        public void Refresh()
        {
            foreach (TrophyRoadQuestBinder liveQuest in LiveQuests)
            {
                liveQuest.Refresh();
            }

            ApplyPresence();
        }

        // PORTED_RVA: 0x4d9f7b0
        public void ApplyPresence()
        {
            bool isCollapsed = _chapter.IsCollapsed;
            ApplyButtonText(isCollapsed);
            ApplyPanelPresence(isCollapsed);
        }

        // PORTED_RVA: 0x4d9f988
        public void SetPanelOpacity(float opacity)
        {
            if (_questPanel != null)
            {
                _questPanel.style.opacity = opacity;
            }
        }

        // PORTED_RVA: 0x4d9fa6c
        public void ClearPanelOpacity()
        {
            if (_questPanel != null)
            {
                _questPanel.style.opacity = StyleKeyword.Null;
            }
        }

        // PORTED_RVA: 0x4d9fb40
        public void ScrollToActivePart()
        {
            if (_isActive)
            {
                _scrollAttemptsLeft = ScrollAttempts;
                ScheduleScroll();
            }
        }

        // PORTED_RVA: 0x4d9fb68
        private void ScheduleScroll()
        {
            _view.QuestScrollCall.Request();
        }

        // PORTED_RVA: 0x4d9f278
        private void CancelPendingScroll()
        {
            _view.QuestScrollCall?.Cancel();
        }

        // PORTED_RVA: 0x4d9fb8c
        private void ReleaseAll()
        {
            _questList?.ReleaseAll();
        }

        // PORTED_RVA: 0x4d9fbe4
        public TrophyRoadQuestBinder Acquire(int index)
        {
            TrophyRoadQuestBinder binder = _questPool.Acquire();
            binder.Bind(_parts[index], index);
            binder.Subscribe();
            return binder;
        }

        // PORTED_RVA: 0x4d9fce0
        public void Release(int index, TrophyRoadQuestBinder binder)
        {
            binder.Unbind();
            _questPool.Release(binder);
        }

        // PORTED_RVA: 0x4d9f7f0
        private void ApplyButtonText(bool isCollapsed)
        {
            Label buttonText = _view.QuestListButtonText;
            string term = isCollapsed ? MoreTerm : HideTerm;
            string translated = LocalizationManager.GetTranslation(term);
            if (buttonText != null)
            {
                buttonText.text = translated ?? string.Empty;
            }
        }

        // PORTED_RVA: 0x4d9f8cc
        private void ApplyPanelPresence(bool isCollapsed)
        {
            if (_questPanel == null || _questList == null)
            {
                return;
            }

            if (isCollapsed)
            {
                CancelPendingLayout();
                if (_questPanel.parent != null)
                {
                    ReleaseAll();
                    _questPanel.parent?.Remove(_questPanel);
                }
                return;
            }

            if (_questPanel.parent == null)
            {
                CancelPendingLayout();
                RebuildLayoutIfChanged();
                _view.Add(_questPanel);
            }
            else if (_hasLayout)
            {
                OnQuestExtentsChanged();
                return;
            }
            else if (!RebuildLayoutIfChanged() && !_needsListUpdate)
            {
                return;
            }

            UpdateList();
        }

        // PORTED_RVA: 0x4da02d8
        private void OnQuestExtentsChanged()
        {
            if (_questList == null || _questPanel == null || _questPanel.parent == null || _chapter.IsCollapsed || _isLayoutPending)
            {
                return;
            }

            _isLayoutPending = true;
            _view.QuestLayoutCall.Request();
        }

        // PORTED_RVA: 0x4d9f4ac
        private void FlushLayout()
        {
            if (!_isLayoutPending)
            {
                return;
            }

            _isLayoutPending = false;
            if (!_chapter.IsCollapsed && _questPanel != null && _questPanel.parent != null)
            {
                UpdateLayoutIfChanged();
            }
        }

        // PORTED_RVA: 0x4d9f250
        private void CancelPendingLayout()
        {
            _isLayoutPending = false;
            _view.QuestLayoutCall?.Cancel();
        }

        // PORTED_RVA: 0x4da02ac
        private void UpdateLayoutIfChanged()
        {
            if (RebuildLayoutIfChanged() || _needsListUpdate)
            {
                UpdateList();
            }
        }

        // PORTED_RVA: 0x4da0344
        public void Suspend()
        {
            _isSuspended = true;
            if (_questViewport != null)
            {
                _questViewport.Handler = null;
            }
        }

        // PORTED_RVA: 0x4da0368
        public void Resume()
        {
            if (!_isSuspended)
            {
                return;
            }

            _isSuspended = false;
            if (_questViewport != null && _questList != null)
            {
                _questViewport.Handler = _questList;
                if (_questPanel != null && _questPanel.parent != null && !_chapter.IsCollapsed)
                {
                    UpdateList();
                }
            }
        }

        // PORTED_RVA: 0x4da0240
        private void UpdateList()
        {
            if (!_isSuspended)
            {
                _questList.Update();
                _needsListUpdate = false;
            }
            else
            {
                _needsListUpdate = true;
            }
        }

        // PORTED_RVA: 0x4d9fd54
        private bool RebuildLayoutIfChanged()
        {
            float leadingInset = GetLeadingInset();
            bool changed = !_hasLayout || _leadingInset != leadingInset || _questExtents.Count != _parts.Count;

            for (int i = 0; i < _parts.Count; i++)
            {
                float extent = TrophyRoadMetrics.GetQuestExtent(_parts[i]);
                if (i < _questExtents.Count)
                {
                    if (_questExtents[i] != extent)
                    {
                        _questExtents[i] = extent;
                        changed = true;
                    }
                }
                else
                {
                    _questExtents.Add(extent);
                }
            }

            if (_questExtents.Count > _parts.Count)
            {
                _questExtents.RemoveRange(_parts.Count, _questExtents.Count - _parts.Count);
            }

            if (!changed)
            {
                return false;
            }

            _questLayout.Rebuild(leadingInset, _questExtents);
            if (_view.QuestList != null)
            {
                _view.QuestList.verticalScrollerVisibility = _questLayout.TotalExtent <= TrophyRoadMetrics.QuestPanelMaxHeight
                    ? ScrollerVisibility.Hidden
                    : ScrollerVisibility.Auto;
            }

            _leadingInset = leadingInset;
            _hasLayout = true;
            return true;
        }

        // PORTED_RVA: 0x4da03d0
        private float GetLeadingInset()
        {
            return _chapter.Chapter.Started ? 0f : TrophyRoadMetrics.QuestListLockedLeading;
        }

        // PORTED_RVA: 0x4d9f2c0
        private void ScrollToActivePartNow()
        {
            if (!_isActive || _chapter.Chapter == null || _view.QuestList == null || _questPanel == null || _questPanel.parent == null)
            {
                return;
            }

            if (_isLayoutPending)
            {
                CancelPendingLayout();
                UpdateLayoutIfChanged();
            }

            _scrollAttemptsLeft--;
            float viewportHeight = _view.QuestList.contentViewport.layout.height;
            float maxScroll = 0f;
            if (float.IsFinite(viewportHeight))
            {
                maxScroll = Mathf.Max(0f, _questLayout.TotalExtent - viewportHeight);
            }

            float targetOffset = 0f;
            if (_chapter.Chapter.Started)
            {
                float partOffset = _questLayout.GetOffset(GetActivePartIndex());
                targetOffset = Mathf.Clamp(partOffset, 0f, maxScroll);
            }

            _view.QuestList.scrollOffset = new Vector2(0f, targetOffset);
            if (_scrollAttemptsLeft >= 1 && Mathf.Abs(_view.QuestList.scrollOffset.y - targetOffset) > ScrollEpsilon)
            {
                ScheduleScroll();
            }
        }

        // PORTED_RVA: 0x4da04d0
        private int GetActivePartIndex()
        {
            for (int i = 0; i < _parts.Count; i++)
            {
                if (_parts[i].InProgress)
                {
                    return i;
                }
            }

            return 0;
        }
    }
}
