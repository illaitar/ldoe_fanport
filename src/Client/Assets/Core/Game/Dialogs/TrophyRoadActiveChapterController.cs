// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadActiveChapterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadActiveChapterController
    {
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;

        // PORTED_RVA: 0x4d74354
        public TrophyRoadActiveChapterController(TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _dialogModel = dialogModel;
            _view = view;
        }

        // PORTED_RVA: 0x4d74398
        public void SelectActiveChapter()
        {
            ITrophyRoadSection currentSection = _dialogModel.SectionSelection.Item;
            if (currentSection == null)
            {
                return;
            }

            if (_view.StartProgress != null)
            {
                _view.StartProgress.EnableInClassList("tr-dialog__start-progress--unlocked", currentSection.IsUnlocked.Value);
            }

            var chapters = currentSection.Chapters.Values;
            if (chapters.Count == 0)
            {
                return;
            }

            ITrophyRoadChapter activeChapter = currentSection.IsUnlocked.Value
                ? chapters.FirstOrDefault(chapter => chapter.InProgress) ?? chapters.Last()
                : chapters.First();

            _dialogModel.ActiveChapter = _dialogModel.Chapters[activeChapter];
            _dialogModel.ChapterSelection.Item = activeChapter;
        }

        // PORTED_RVA: 0x4d74914
        public void ApplyExpandedState(ITrophyRoadChapter oldChapter, ITrophyRoadChapter newChapter)
        {
            foreach (TrophyRoadChapterModel chapter in _dialogModel.SectionChapters)
            {
                if (chapter.Chapter == newChapter)
                {
                    if (oldChapter != newChapter || _dialogModel.IsChapterSelectedByClick)
                    {
                        chapter.IsExpanded = !chapter.IsExpanded;
                    }
                }
                else
                {
                    chapter.IsExpanded = false;
                }
            }
        }

        // PORTED_RVA: 0x4d74a98
        public void RequestExpand(TrophyRoadChapterModel chapter)
        {
            _dialogModel.ExpandRequest.Call(chapter, _dialogModel.IsChapterSelectionAnimated);
        }

        // PORTED_RVA: 0x4d74ac0
        public void RequestAlign(ITrophyRoadChapter chapter, bool isAnimated)
        {
            if (chapter != null && _dialogModel.Chapters.TryGetValue(chapter, out TrophyRoadChapterModel model))
            {
                _dialogModel.AlignRequest.Call(model, isAnimated);
            }
        }
    }
}
