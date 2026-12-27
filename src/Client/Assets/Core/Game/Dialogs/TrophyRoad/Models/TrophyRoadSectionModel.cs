// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadSectionModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public class TrophyRoadSectionModel : BaseCoreController, ITrophyRoadSection, IController
    {
        private readonly EntityContext _context;
        private IRequirementObserver _requirementObserver;

        // PORTED_RVA: 0x4e0ad20
        // PORTED_RVA: 0x4e0add0
        public event Action<string> ChapterCompleted;

        // PORTED_RVA: 0x4e0ae80
        // PORTED_RVA: 0x4e0af1c
        public event Action PremiumStateChanged;

        // PORTED_RVA: 0x4e0afb8
        // PORTED_RVA: 0x4e0b054
        public event Action StateChanged;

        // PORTED_RVA: 0x4e0b0f0
        // PORTED_RVA: 0x4e0b18c
        public event Action PartChanged;

        // PORTED_RVA: 0x4e0b228
        // PORTED_RVA: 0x4e0b2c4
        public event Action PartCompleted;

        // PORTED_RVA: 0x4e0b360
        IProperty<bool> ITrophyRoadSection.IsNew => IsNew;

        // PORTED_RVA: 0x4e0b368
        public Property<bool> IsNew { get; }

        // PORTED_RVA: 0x4e0b370
        public SectionDescription Description { get; }

        // PORTED_RVA: 0x4e0b378
        public string ChainId { get; }

        // PORTED_RVA: 0x4e0b380
        public IDictionary<string, ITrophyRoadChapter> Chapters { get; }

        // PORTED_RVA: 0x4e0b388
        IProperty<bool> ITrophyRoadSection.IsUnlocked => IsUnlocked;

        // PORTED_RVA: 0x4e0b390
        public Property<bool> IsUnlocked { get; }

        // PORTED_RVA: 0x4e0b398
        public TrophyRoadSectionModel(EntityContext context, SectionDescription description, IDictionary<string, ITrophyRoadChapter> chapters, string chainId)
        {
            IsNew = new Property<bool>(false);
            IsUnlocked = new Property<bool>(false);
            _context = context;
            Description = description;
            Chapters = chapters;
            ChainId = chainId;
        }

        // PORTED_RVA: 0x4e0b4ac
        protected override void OnActivate()
        {
            foreach (ITrophyRoadChapter chapter in Chapters.Values)
            {
                chapter.Activate();
                chapter.OnCompleted += OnChapterCompleted;
                chapter.PremiumStateChanged += OnChapterPremiumChanged;
                chapter.PartChanged += OnChapterPartChanged;
                chapter.PartCompleted += OnChapterPartCompleted;
            }

            if (Description.Requirement.Check(_context.Player, _context.Arguments))
            {
                IsUnlocked.Value = true;
                StartNextChapter();
                return;
            }

            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(Description.Requirement.Type, _context.Player, Description.Requirement);
            _requirementObserver.Attach();
            _requirementObserver.Completed += OnRequirementCompleted;
        }

        // PORTED_RVA: 0x4e0bf88
        public bool TryGetActiveChapter(out ITrophyRoadChapter chapter)
        {
            chapter = Chapters.Values.FirstOrDefault(model => model.InProgress);
            return chapter != null;
        }

        // PORTED_RVA: 0x4e0c134
        private ITrophyRoadChapter SelectChapterToStart()
        {
            ITrophyRoadChapter chapter = Chapters.Values.FirstOrDefault(c => !c.Completed);
            return chapter != null && chapter.InProgress ? null : chapter;
        }

        // PORTED_RVA: 0x4e0be9c
        private void StartNextChapter()
        {
            if (!IsUnlocked.Value)
            {
                return;
            }

            ITrophyRoadChapter chapter = SelectChapterToStart();
            if (chapter == null)
            {
                return;
            }

            chapter.Start();
            StateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e0c338
        private void OnRequirementCompleted(IRequirementObserver observer)
        {
            if (IsUnlocked.Value)
            {
                return;
            }

            IsUnlocked.Value = true;
            StartNextChapter();
            StateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e0c3cc
        private void OnChapterCompleted(string chapterId)
        {
            StartNextChapter();
            ChapterCompleted?.Invoke(chapterId);
        }

        // PORTED_RVA: 0x4e0c410
        private void OnChapterPremiumChanged()
        {
            PremiumStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e0c42c
        private void OnChapterPartChanged()
        {
            PartChanged?.Invoke();
        }

        // PORTED_RVA: 0x4e0c448
        private void OnChapterPartCompleted()
        {
            PartCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4e0c464
        protected override void OnDeactivate()
        {
            foreach (ITrophyRoadChapter chapter in Chapters.Values)
            {
                chapter.OnCompleted -= OnChapterCompleted;
                chapter.PremiumStateChanged -= OnChapterPremiumChanged;
                chapter.PartChanged -= OnChapterPartChanged;
                chapter.PartCompleted -= OnChapterPartCompleted;
                chapter.Deactivate();
            }

            if (_requirementObserver != null)
            {
                _requirementObserver.Completed -= OnRequirementCompleted;
                _requirementObserver.Detach();
            }
        }
    }
}
