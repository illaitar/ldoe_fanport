// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterExpandController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterExpandController : IController, IFrameTickHandler
    {
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly Selection<ITrophyRoadSection> _sectionSelection;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly List<float> _widthFrom;
        private readonly List<float> _widthTo;
        private float _widthElapsedMs;

        // PORTED_RVA: 0x4d78124
        public TrophyRoadChapterExpandController(TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _widthFrom = new List<float>();
            _widthTo = new List<float>();
            _dialogModel = dialogModel;
            _sectionSelection = dialogModel.SectionSelection;
            _view = view;
        }

        // PORTED_RVA: 0x4d78218
        public void Activate()
        {
            _view.WidthTick.Handler = this;
            _dialogModel.ExpandRequest.Requested.OnCall += OnExpandRequested;
            _sectionSelection.Selected += OnSectionSelected;
            _view.ContentViewport?.contentViewport.RegisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
        }

        // PORTED_RVA: 0x4d78438
        public void Deactivate()
        {
            _dialogModel.ExpandRequest.Requested.OnCall -= OnExpandRequested;
            _sectionSelection.Selected -= OnSectionSelected;
            _view.ContentViewport?.contentViewport.UnregisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
            CancelAnimation();
            _view.WidthTick.Stop();
            _view.WidthTick.Handler = null;
            _dialogModel.ExpandRequest.Clear();
        }

        // PORTED_RVA: 0x4d78810
        private void OnExpandRequested()
        {
            TrophyRoadChapterModel chapter = _dialogModel.ExpandRequest.Chapter;
            bool isAnimated = _dialogModel.ExpandRequest.IsAnimated;
            CaptureWidthTargets();
            if (isAnimated && _view.ContentViewport != null && HasWidthChange())
            {
                MarkAnimatingChapters();
                _widthElapsedMs = 0f;
                _dialogModel.IsChaptersAnimating.Value = true;
                _view.WidthTick.Start();
                ApplyAnimatedWidths(0f);
                _dialogModel.AlignRequest.Call(chapter, true);
                return;
            }

            CancelAnimation();
            ApplyTargetWidths();
            _dialogModel.LayoutChanged.Call();
            _dialogModel.AlignRequest.Call(chapter, isAnimated);
        }

        // PORTED_RVA: 0x4d78f60
        private void OnSectionSelected(Selection<ITrophyRoadSection> self, ITrophyRoadSection oldSection, ITrophyRoadSection newSection)
        {
            CancelAnimation();
        }

        // PORTED_RVA: 0x4d78f64
        private void OnViewportGeometryChanged(GeometryChangedEvent geometryEvent)
        {
            CancelAnimation();
        }

        // PORTED_RVA: 0x4d78f68
        public void OnFrameTick(FrameTick tick, TimerState state)
        {
            if (!_dialogModel.IsChaptersAnimating.Value)
            {
                _view.WidthTick.Stop();
                return;
            }

            _widthElapsedMs += state.deltaTime;
            float progress = Mathf.Clamp01(_widthElapsedMs / ScrollViewGlide.DurationMs);
            ApplyAnimatedWidths(ScrollViewGlide.Ease(progress));
            if (progress >= 1f)
            {
                FinishAnimation();
            }
        }

        // PORTED_RVA: 0x4d78e24
        private void ApplyAnimatedWidths(float eased)
        {
            for (int i = 0; i < _dialogModel.SectionChapters.Count && i < _widthFrom.Count; i++)
            {
                _dialogModel.SectionChapters[i].Width = Mathf.LerpUnclamped(_widthFrom[i], _widthTo[i], eased);
            }

            _dialogModel.LayoutChanged.Call();
        }

        // PORTED_RVA: 0x4d7905c
        private void FinishAnimation()
        {
            CancelAnimation();
            ApplyTargetWidths();
            _dialogModel.LayoutChanged.Call();
        }

        // PORTED_RVA: 0x4d78684
        private void CancelAnimation()
        {
            if (!_dialogModel.IsChaptersAnimating.Value)
            {
                return;
            }

            _dialogModel.IsChaptersAnimating.Value = false;
            _view.WidthTick.Stop();
            foreach (TrophyRoadChapterModel sectionChapter in _dialogModel.SectionChapters)
            {
                sectionChapter.IsAnimating = false;
            }
        }

        // PORTED_RVA: 0x4d78c1c
        private void ApplyTargetWidths()
        {
            foreach (TrophyRoadChapterModel sectionChapter in _dialogModel.SectionChapters)
            {
                sectionChapter.Width = sectionChapter.TargetWidth;
            }
        }

        // PORTED_RVA: 0x4d78944
        private void CaptureWidthTargets()
        {
            _widthFrom.Clear();
            _widthTo.Clear();
            foreach (TrophyRoadChapterModel sectionChapter in _dialogModel.SectionChapters)
            {
                float current = sectionChapter.Width > 0f ? sectionChapter.Width : sectionChapter.TargetWidth;
                _widthFrom.Add(current);
                _widthTo.Add(sectionChapter.TargetWidth);
            }
        }

        // PORTED_RVA: 0x4d78d50
        private void MarkAnimatingChapters()
        {
            for (int i = 0; i < _dialogModel.SectionChapters.Count && i < _widthFrom.Count; i++)
            {
                _dialogModel.SectionChapters[i].IsAnimating = IsIndexAnimating(i);
            }
        }

        // PORTED_RVA: 0x4d78ba4
        private bool HasWidthChange()
        {
            for (int i = 0; i < _widthFrom.Count; i++)
            {
                if (IsIndexAnimating(i))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4d79090
        private bool IsIndexAnimating(int index)
        {
            if (index < 0 || index >= _widthFrom.Count)
            {
                return false;
            }

            return !Mathf.Approximately(_widthFrom[index], _widthTo[index]);
        }
    }
}
