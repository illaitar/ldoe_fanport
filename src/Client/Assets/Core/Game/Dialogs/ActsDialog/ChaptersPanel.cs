// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ChaptersPanel
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Manager;
using LdoeClient.Utils;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public class ChaptersPanel : ExpandingItemsCollectionController
    {
        [SerializeField]
        private List<ChapterContainer> _chapterContainers;
        private readonly List<ChapterController> _chapters;
        private GameManager _manager;
        private IActDescription _actDescription;
        private List<ChapterDescription> _chapterDescriptions;
        private readonly Selection<ChapterDescription> _chapterSelection;
        private bool _isShow;

        // PORTED_RVA: 0x52dd044
        public void Init(GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
        }

        // PORTED_RVA: 0x52dd080
        public void Setup(IActDescription actDescription)
        {
            foreach (ChapterController chapter in _chapters)
            {
                chapter.ItemExpanded -= OnChapterExpanded;
                chapter.Deactivate();
            }

            _chapters.Clear();
            _actDescription = actDescription;
            _chapterDescriptions = _actDescription.ChaptersDescriptions;
            _chapterSelection.Item = GetOpenChapter(_chapterDescriptions);
            for (int i = 0; i < _chapterContainers.Count; i++)
            {
                if (i >= _chapterDescriptions.Count)
                {
                    _chapterContainers[i].SetActive(false);
                    continue;
                }

                ChapterController chapter = new ChapterController(_chapterContainers[i], _manager, _actDescription, _chapterDescriptions[i], _chapterSelection);
                chapter.Activate();
                chapter.ItemExpanded += OnChapterExpanded;
                _chapters.Add(chapter);
            }
        }

        // PORTED_RVA: 0x52dd6c8
        private void OnChapterExpanded(IExpandingActsItem item)
        {
            RunScrollAnimation(item.Rect.localPosition.x, item.Rect.rect.width, false);
        }

        // PORTED_RVA: 0x52dd820
        public void Show()
        {
            if (_isShow)
            {
                return;
            }

            _isShow = true;
            for (int i = 0; i < _chapters.Count; i++)
            {
                if (i < _chapterDescriptions.Count)
                {
                    _chapters[i].Show();
                }
                else
                {
                    _chapters[i].Hide();
                }
            }

            ExpandingActsItemControllerBase<ChapterDescription> controller = GetControllerByDescription(_chapterSelection.Item);
            if (controller != null)
            {
                SetScrollToRect(controller.Rect);
            }
        }

        // PORTED_RVA: 0x52dd554
        private ChapterDescription GetOpenChapter(List<ChapterDescription> chapterDescriptions)
        {
            for (int i = chapterDescriptions.Count - 1; i >= 0; i--)
            {
                if (chapterDescriptions[i].AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    return chapterDescriptions[i];
                }
            }

            return null;
        }

        // PORTED_RVA: 0x52dd9ac
        private ExpandingActsItemControllerBase<ChapterDescription> GetControllerByDescription(ChapterDescription description)
        {
            return _chapters.FirstOrDefault(chapter => chapter.Description == description);
        }

        // PORTED_RVA: 0x52dda9c
        public void Hide()
        {
            _isShow = false;
            foreach (ChapterController chapter in _chapters)
            {
                chapter.ItemExpanded -= OnChapterExpanded;
                chapter.Hide();
            }
        }

        // PORTED_RVA: 0x52ddc68
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _isShow = false;
            foreach (ChapterController chapter in _chapters)
            {
                chapter.ItemExpanded -= OnChapterExpanded;
                chapter.Deactivate();
            }
        }

        // PORTED_RVA: 0x52dde34
        public ChaptersPanel()
        {
            _chapters = new List<ChapterController>();
            _chapterSelection = new Selection<ChapterDescription>();
        }
    }
}
