// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChaptersController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChaptersController : IController
    {
        private readonly GameManager _manager;
        private readonly TrophyRoadDialogModel _dialogModel;
        private readonly NewTrophyRoadDialogContainer _view;
        private readonly TrophyRoadChapterPrewarm _prewarm;
        private readonly TrophyRoadChapterListController _list;
        private readonly TrophyRoadChapterLayoutController _layout;
        private readonly TrophyRoadActiveChapterController _activeChapter;

        // PORTED_RVA: 0x4da1d8c
        public TrophyRoadChaptersController(GameManager manager, TrophyRoadDialogModel dialogModel, NewTrophyRoadDialogContainer view)
        {
            _manager = manager;
            _dialogModel = dialogModel;
            _view = view;
            _prewarm = new TrophyRoadChapterPrewarm(manager);
            _list = new TrophyRoadChapterListController(manager, dialogModel, view);
            _layout = new TrophyRoadChapterLayoutController(dialogModel, view);
            _activeChapter = new TrophyRoadActiveChapterController(dialogModel, view);
        }

        // PORTED_RVA: 0x4da1f08
        public void Activate()
        {
            ITrophyRoadModel trophyRoad = _manager.Player.TrophyRoad;
            _list.Activate();
            _dialogModel.SectionSelection.Selected += OnSectionSelected;
            _dialogModel.ChapterSelection.Selected += OnChapterSelected;
            trophyRoad.Awarded += OnModelChanged;
            trophyRoad.ChapterCompleted += OnModelChanged;
            trophyRoad.PremiumStateChanged += OnModelChanged;
            trophyRoad.SyncRewardsChanged += OnModelChanged;
            _dialogModel.ContentWidth.Changed += OnContentWidthChanged;
            _dialogModel.LayoutChanged.OnCall += OnLayoutChanged;
            if (_view.ContentViewport != null)
            {
                _view.ContentViewport.contentViewport.RegisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
            }

            Refresh();
        }

        // PORTED_RVA: 0x4da2450
        public void Deactivate()
        {
            ITrophyRoadModel trophyRoad = _manager.Player.TrophyRoad;
            _prewarm.Cancel();
            _dialogModel.SectionSelection.Selected -= OnSectionSelected;
            _dialogModel.ChapterSelection.Selected -= OnChapterSelected;
            trophyRoad.Awarded -= OnModelChanged;
            trophyRoad.ChapterCompleted -= OnModelChanged;
            trophyRoad.PremiumStateChanged -= OnModelChanged;
            trophyRoad.SyncRewardsChanged -= OnModelChanged;
            _dialogModel.ContentWidth.Changed -= OnContentWidthChanged;
            _dialogModel.LayoutChanged.OnCall -= OnLayoutChanged;
            if (_view.ContentViewport != null)
            {
                _view.ContentViewport.contentViewport.UnregisterCallback<GeometryChangedEvent>(OnViewportGeometryChanged);
            }

            _list.Deactivate();
            _dialogModel.SectionChapters.Clear();
            _dialogModel.ActiveChapter = null;
        }

        // PORTED_RVA: 0x4da23dc
        private void Refresh()
        {
            if (!_dialogModel.IsChaptersAnimating.Value)
            {
                _layout.RebuildAll();
            }

            _list.Update();
            _list.RefreshChapters();
        }

        // PORTED_RVA: 0x4da2984
        private void OnModelChanged()
        {
            Refresh();
            _activeChapter.SelectActiveChapter();
        }

        // PORTED_RVA: 0x4da29a8
        private void OnSectionSelected(Selection<ITrophyRoadSection> self, ITrophyRoadSection oldSection, ITrophyRoadSection newSection)
        {
            if (newSection == null)
            {
                return;
            }

            ScrollViewInertia.Stop(_view.ContentViewport);
            _list.ReleaseAll();
            _dialogModel.SelectSectionChapters(newSection);
            _layout.RebuildAll();
            _prewarm.Start(newSection);
            _list.StartViewPrewarm();
            _activeChapter.SelectActiveChapter();
        }

        // PORTED_RVA: 0x4da2ed8
        private void OnChapterSelected(Selection<ITrophyRoadChapter> self, ITrophyRoadChapter oldChapter, ITrophyRoadChapter newChapter)
        {
            if (newChapter == null)
            {
                return;
            }

            _activeChapter.ApplyExpandedState(oldChapter, newChapter);
            _layout.RebuildTargetWidths();
            TrophyRoadChapterModel chapterModel = _dialogModel.Chapters[newChapter];
            _activeChapter.RequestExpand(chapterModel);
            _list.ScrollToActivePart(chapterModel.Index);
        }

        // PORTED_RVA: 0x4da3000
        private void OnLayoutChanged()
        {
            _layout.Rebuild();
            _list.Update();
            _list.ApplyFrames();
        }

        // PORTED_RVA: 0x4da3034
        private void OnContentWidthChanged(float oldValue, float newValue)
        {
            ITrophyRoadChapter currentItem = _dialogModel.ChapterSelection.Item;
            if (currentItem != null)
            {
                _activeChapter.RequestAlign(currentItem, false);
            }
        }

        // PORTED_RVA: 0x4da3094
        private void OnViewportGeometryChanged(GeometryChangedEvent geometryEvent)
        {
            _layout.RebuildAll();
            _list.Update();
            _list.ApplyFrames();
            ITrophyRoadChapter currentItem = _dialogModel.ChapterSelection.Item;
            if (currentItem != null)
            {
                _activeChapter.RequestAlign(currentItem, false);
            }
        }
    }
}
