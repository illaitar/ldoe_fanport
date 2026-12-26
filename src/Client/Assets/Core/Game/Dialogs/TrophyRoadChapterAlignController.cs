// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterAlignController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterAlignController : IController, IDeferredCallHandler, IScrollViewGlideHandler
    {
        private const float AlignEpsilon = 0.5f;

        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly Selection<ITrophyRoadSection> _sectionSelection;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly VirtualListLayout _targetLayout;
        private readonly System.Collections.Generic.List<float> _targetExtents;
        private ScrollViewGlide _glide;
        private TrophyRoadChapterModel _pendingAlign;

        // PORTED_RVA: 0x4d74cc4
        public TrophyRoadChapterAlignController(TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _targetLayout = new VirtualListLayout();
            _targetExtents = new System.Collections.Generic.List<float>();
            _dialogModel = dialogModel;
            _sectionSelection = dialogModel.SectionSelection;
            _view = view;
        }

        // PORTED_RVA: 0x4d74dcc
        public void Activate()
        {
            _view.AlignCall.Handler = this;
            if (_view.ContentViewport != null)
            {
                _glide = _view.ChapterGlide;
                _glide.Handler = this;
                _view.ContentViewport.contentContainer.RegisterCallback<GeometryChangedEvent>(OnContentGeometryChanged);
                _view.ContentViewport.horizontalScroller.valueChanged += OnScrollChanged;
            }

            if (_view.CurrentChapterButton != null)
            {
                _view.CurrentChapterButton.clicked += OnCurrentChapterClicked;
            }

            _dialogModel.AlignRequest.Requested.OnCall += OnAlignRequested;
            _dialogModel.LayoutChanged.OnCall += OnLayoutChanged;
            _sectionSelection.Selected += OnSectionSelected;
        }

        // PORTED_RVA: 0x4d75134
        public void Deactivate()
        {
            _dialogModel.AlignRequest.Requested.OnCall -= OnAlignRequested;
            _dialogModel.LayoutChanged.OnCall -= OnLayoutChanged;
            _sectionSelection.Selected -= OnSectionSelected;
            if (_view.CurrentChapterButton != null)
            {
                _view.CurrentChapterButton.clicked -= OnCurrentChapterClicked;
            }

            if (_view.ContentViewport != null)
            {
                _view.ContentViewport.contentContainer.UnregisterCallback<GeometryChangedEvent>(OnContentGeometryChanged);
                _view.ContentViewport.horizontalScroller.valueChanged -= OnScrollChanged;
            }

            if (_glide != null)
            {
                _glide.Stop();
                _glide.Handler = null;
                _glide = null;
            }

            _view.AlignCall.Cancel();
            _view.AlignCall.Handler = null;
            _pendingAlign = null;
            _dialogModel.AlignRequest.Clear();
        }

        // PORTED_RVA: 0x4d754e8
        private void OnAlignRequested()
        {
            TrophyRoadChapterModel chapter = _dialogModel.AlignRequest.Chapter;
            if (chapter == null || _view.ContentViewport == null)
            {
                return;
            }

            _pendingAlign = chapter;
            if (_dialogModel.AlignRequest.IsAnimated && _glide != null && TryGetTargetOffset(chapter, out float offset))
            {
                ScrollViewInertia.Stop(_view.ContentViewport);
                if (_glide.TryStart(offset))
                {
                    return;
                }
            }

            _glide?.Stop();
            _view.AlignCall.Request();
        }

        // PORTED_RVA: 0x4d75810
        public void OnDeferredCall(DeferredCall call)
        {
            TryAlignPending();
        }

        // PORTED_RVA: 0x4d75948
        private void OnLayoutChanged()
        {
            TryAlignPending();
        }

        // PORTED_RVA: 0x4d7594c
        private void OnContentGeometryChanged(GeometryChangedEvent geometryEvent)
        {
            TryAlignPending();
        }

        // PORTED_RVA: 0x4d75950
        private void OnSectionSelected(Selection<ITrophyRoadSection> self, ITrophyRoadSection oldSection, ITrophyRoadSection newSection)
        {
            _glide?.Stop();
            _pendingAlign = null;
        }

        // PORTED_RVA: 0x4d75814
        private void TryAlignPending()
        {
            if (_pendingAlign == null || _view.ContentViewport == null || _dialogModel.IsChaptersAnimating.Value)
            {
                return;
            }

            if (_glide != null && _glide.IsRunning)
            {
                return;
            }

            if (!TryGetAlignOffset(_dialogModel.ChapterLayout, _pendingAlign, out float offset, out _))
            {
                return;
            }

            ScrollViewInertia.Stop(_view.ContentViewport);
            _view.ContentViewport.scrollOffset = new Vector2(offset, 0f);
            if (Mathf.Abs(_view.ContentViewport.scrollOffset.x - offset) <= AlignEpsilon)
            {
                _pendingAlign = null;
                UpdateCurrentChapterButton();
            }
        }

        // PORTED_RVA: 0x4d75bb4
        public void OnGlideCompleted()
        {
            TryAlignPending();
        }

        // PORTED_RVA: 0x4d75bb8
        public void OnGlideCanceled()
        {
            _pendingAlign = null;
            UpdateCurrentChapterButton();
        }

        // PORTED_RVA: 0x4d755e0
        private bool TryGetTargetOffset(TrophyRoadChapterModel chapter, out float offset)
        {
            _targetExtents.Clear();
            foreach (TrophyRoadChapterModel sectionChapter in _dialogModel.SectionChapters)
            {
                _targetExtents.Add(sectionChapter.TargetWidth);
            }

            _targetLayout.Rebuild(_dialogModel.ChapterLayout.LeadingInset, _targetExtents);
            return TryGetAlignOffset(_targetLayout, chapter, out offset, out _);
        }

        // PORTED_RVA: 0x4d7597c
        private bool TryGetAlignOffset(VirtualListLayout layout, TrophyRoadChapterModel chapter, out float offset, out float width)
        {
            offset = 0f;
            width = 0f;
            if (chapter == null || _view.ContentViewport == null)
            {
                return false;
            }

            float viewportWidth = _view.ContentViewport.contentViewport.layout.width;
            if (float.IsNaN(viewportWidth) || viewportWidth <= 0f)
            {
                return false;
            }

            if (!TryGetAlignInset(out float inset))
            {
                return false;
            }

            float maxOffset = Mathf.Max(0f, layout.TotalExtent - viewportWidth);
            width = layout.GetExtent(chapter.Index);
            float targetInset = chapter.IsCollapsedByState ? (viewportWidth - width) * 0.5f : inset;
            offset = Mathf.Clamp(layout.GetOffset(chapter.Index) - targetInset, 0f, maxOffset);
            return width > 0f;
        }

        // PORTED_RVA: 0x4d75bd8
        private bool TryGetAlignInset(out float inset)
        {
            inset = 0f;
            if (_view.Tabs == null)
            {
                return true;
            }

            inset = _view.Tabs.ChangeCoordinatesTo(_view.ContentViewport.contentViewport, Vector2.zero).x;
            return !float.IsNaN(inset) && !float.IsInfinity(inset);
        }

        // PORTED_RVA: 0x4d75c84
        private void OnCurrentChapterClicked()
        {
            TrophyRoadChapterModel activeChapter = _dialogModel.ActiveChapter;
            if (activeChapter == null)
            {
                return;
            }

            ScrollViewInertia.Stop(_view.ContentViewport);
            _dialogModel.SelectChapterAnimated(activeChapter.Chapter);
        }

        // PORTED_RVA: 0x4d75ce0
        private void OnScrollChanged(float value)
        {
            UpdateCurrentChapterButton();
        }

        // PORTED_RVA: 0x4d75af8
        private void UpdateCurrentChapterButton()
        {
            if (_view.CurrentChapterButton == null || _pendingAlign != null)
            {
                return;
            }

            if (!TryGetAlignOffset(_dialogModel.ChapterLayout, _dialogModel.ActiveChapter, out float offset, out float width))
            {
                SetCurrentChapterButtonSide(false, false);
                return;
            }

            float delta = _view.ContentViewport.scrollOffset.x - offset;
            if (Mathf.Abs(delta) <= width * 0.5f)
            {
                SetCurrentChapterButtonSide(false, false);
                return;
            }

            SetCurrentChapterButtonSide(delta > 0f, delta < 0f);
        }

        // PORTED_RVA: 0x4d75ce4
        private void SetCurrentChapterButtonSide(bool isLeft, bool isRight)
        {
            _view.CurrentChapterButton.EnableInClassList("tr-dialog__current-chapter--left", isLeft);
            _view.CurrentChapterButton.EnableInClassList("tr-dialog__current-chapter--right", isRight);
        }
    }
}
