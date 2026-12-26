// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterProgressController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterProgressController
    {
        private readonly NewTrophyRoadChapterContainer _view;
        private readonly VisualElement _layer;
        private readonly VirtualListLayout _layout;
        private TrophyRoadChapterModel _chapter;

        // PORTED_RVA: 0x4d9e5fc
        public TrophyRoadChapterProgressController(NewTrophyRoadChapterContainer view, VisualElement layer, VirtualListLayout layout)
        {
            _view = view;
            _layer = layer;
            _layout = layout;
        }

        // PORTED_RVA: 0x4d9e65c
        public void Bind(TrophyRoadChapterModel chapter, IReadOnlyList<ITrophyRoadChapterPart> parts)
        {
            _chapter = chapter;
            SyncSegments(parts.Count);
            if (_view.ProgressBar != null && _layer != null)
            {
                _layer.Add(_view.ProgressBar);
            }
        }

        // PORTED_RVA: 0x4d9e8a4
        public void Unbind()
        {
            _view.ProgressBar?.RemoveFromHierarchy();
            _chapter = null;
        }

        // PORTED_RVA: 0x4d9e8dc
        public void ApplyLayout()
        {
            if (_chapter == null || _view.ProgressBar == null)
            {
                return;
            }

            _view.ProgressBar.style.left = _layout.GetOffset(_chapter.Index);
            _view.ProgressBar.style.width = _layout.GetExtent(_chapter.Index);
            _view.ProgressBar.EnableInClassList("tr-chapter__progress-bar--collapsed", _chapter.IsCollapsed);
        }

        // PORTED_RVA: 0x4d9eacc
        public void Refresh()
        {
            if (_chapter == null)
            {
                return;
            }

            ApplyLayout();
            if (_view.ProgressLine != null)
            {
                float progress = _chapter.Chapter.Started ? Mathf.Clamp01(_chapter.Chapter.GetProgress()) * 100f : 0f;
                _view.ProgressLine.style.width = Length.Percent(progress);
            }
        }

        // PORTED_RVA: 0x4d9e754
        private void SyncSegments(int partCount)
        {
            VisualElement segments = _view.ProgressSegments;
            if (segments == null)
            {
                return;
            }

            while (segments.childCount < partCount)
            {
                VisualElement segment = new VisualElement
                {
                    pickingMode = PickingMode.Ignore
                };
                segment.AddToClassList("tr-chapter__progress-segment");
                segments.Add(segment);
            }

            for (int i = 0; i < segments.childCount; i++)
            {
                segments[i].EnableInClassList("tr-hidden", i >= partCount);
            }
        }
    }
}
