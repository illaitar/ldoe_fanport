// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterLayoutController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterLayoutController
    {
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly List<float> _extents;

        // PORTED_RVA: 0x4d9ac74
        public TrophyRoadChapterLayoutController(TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _extents = new List<float>();
            _dialogModel = dialogModel;
            _view = view;
        }

        // PORTED_RVA: 0x4d9ad2c
        public void RebuildAll()
        {
            RebuildTargetWidths();
            ApplyTargetWidths();
            Rebuild();
        }

        // PORTED_RVA: 0x4d9ad4c
        public void RebuildTargetWidths()
        {
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                chapter.TargetWidth = chapter.IsCollapsedByState ? 526f : 1232f;
            }
        }

        // PORTED_RVA: 0x4d9aec4
        private void ApplyTargetWidths()
        {
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                chapter.Width = chapter.TargetWidth;
            }
        }

        // PORTED_RVA: 0x4d9aff8
        public void Rebuild()
        {
            float inset = _view.StartProgress != null ? _view.StartProgress.resolvedStyle.width : 0f;
            _extents.Clear();
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                _extents.Add(chapter.Width);
            }

            _dialogModel.ChapterLayout.Rebuild(inset, _extents);
        }
    }
}
