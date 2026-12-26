// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadDialogModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Models.Dialogs;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadDialogModel : DialogModel
    {
        public const string DialogId = "new_trophy_road_dialog";

        private readonly Dictionary<ITrophyRoadChapter, TrophyRoadChapterModel> _chapters;

        public Selection<ITrophyRoadSection> SectionSelection { get; }
        public Selection<ITrophyRoadChapter> ChapterSelection { get; }
        public Property<float> ContentWidth { get; }
        public VirtualListLayout ChapterLayout { get; }
        public Property<bool> IsChaptersAnimating { get; }
        public TrophyRoadChapterModel ActiveChapter { get; set; }
        public Trigger LayoutChanged { get; }
        public TrophyRoadChapterRequest ExpandRequest { get; }
        public TrophyRoadChapterRequest AlignRequest { get; }

        // PORTED_RVA: 0x4da9260
        public IReadOnlyDictionary<ITrophyRoadChapter, TrophyRoadChapterModel> Chapters => _chapters;

        public List<TrophyRoadChapterModel> SectionChapters { get; }
        public bool IsChapterSelectedByClick { get; private set; }
        public bool IsChapterSelectionAnimated { get; private set; }

        // PORTED_RVA: 0x4da9290
        public TrophyRoadDialogModel(OverlayDialogDescription description, ITrophyRoadModel trophyRoad)
            : base(description)
        {
            SectionSelection = new Selection<ITrophyRoadSection>();
            ChapterSelection = new Selection<ITrophyRoadChapter>();
            ContentWidth = new Property<float>(0f);
            ChapterLayout = new VirtualListLayout();
            IsChaptersAnimating = new Property<bool>(false);
            LayoutChanged = new Trigger();
            ExpandRequest = new TrophyRoadChapterRequest();
            AlignRequest = new TrophyRoadChapterRequest();
            SectionChapters = new List<TrophyRoadChapterModel>();
            _chapters = new Dictionary<ITrophyRoadChapter, TrophyRoadChapterModel>();
            AddChapters(trophyRoad);
        }

        // PORTED_RVA: 0x4da9d70
        public void SelectChapterByClick(ITrophyRoadChapter chapter)
        {
            IsChapterSelectedByClick = true;
            IsChapterSelectionAnimated = true;
            ChapterSelection.Item = chapter;
            IsChapterSelectedByClick = false;
            IsChapterSelectionAnimated = false;
        }

        // PORTED_RVA: 0x4da9dd8
        public void SelectChapterAnimated(ITrophyRoadChapter chapter)
        {
            IsChapterSelectionAnimated = true;
            ChapterSelection.Item = chapter;
            IsChapterSelectionAnimated = false;
        }

        // PORTED_RVA: 0x4da2a3c
        public void SelectSectionChapters(ITrophyRoadSection section)
        {
            SectionChapters.Clear();
            foreach (ITrophyRoadChapter chapter in section.Chapters.Values)
            {
                TrophyRoadChapterModel model = _chapters[chapter];
                model.Index = SectionChapters.Count;
                SectionChapters.Add(model);
            }
        }

        // PORTED_RVA: 0x4da9590
        private void AddChapters(ITrophyRoadModel trophyRoad)
        {
            foreach (ITrophyRoadSection section in trophyRoad.Sections.Values)
            {
                bool isFirstInSection = true;
                foreach (ITrophyRoadChapter chapter in section.Chapters.Values)
                {
                    _chapters[chapter] = new TrophyRoadChapterModel(chapter, new TrophyRoadChapterPlacement(section.Description, isFirstInSection));
                    isFirstInSection = false;
                }
            }
        }
    }
}
