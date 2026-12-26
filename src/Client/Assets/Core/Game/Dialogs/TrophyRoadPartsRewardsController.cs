// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadPartsRewardsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Common.ReactCore;
using Common.ReactCoreExtensions;
using Common.ReactCoreExtensions.Controllers;
using Common.ReactCoreExtensions.EventCollections;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadPartsRewardsController : DictionaryGroupController<ITrophyRoadChapterPart>
    {
        private sealed class PartController : IController
        {
            private readonly ITrophyRoadChapterPart _part;
            private readonly Action _rewardsAvailabilityChanged;

            // PORTED_RVA: 0x4daa658
            public PartController(ITrophyRoadChapterPart part, Action rewardsAvailabilityChanged)
            {
                _part = part;
                _rewardsAvailabilityChanged = rewardsAvailabilityChanged;
            }

            // PORTED_RVA: 0x4daa69c
            public void Activate()
            {
                _part.RewardsAvailabilityChanged += _rewardsAvailabilityChanged;
            }

            // PORTED_RVA: 0x4daa748
            public void Deactivate()
            {
                _part.RewardsAvailabilityChanged -= _rewardsAvailabilityChanged;
            }
        }

        private readonly Action _rewardsAvailabilityChanged;

        // PORTED_RVA: 0x4da4c6c
        public TrophyRoadPartsRewardsController(IEnumerable<ITrophyRoadChapter> chapters, Action rewardsAvailabilityChanged)
            : base(CollectParts(chapters))
        {
            _rewardsAvailabilityChanged = rewardsAvailabilityChanged;
        }

        // PORTED_RVA: 0x4daa5ec
        protected override IController CreateController(ITrophyRoadChapterPart part, bool isNew)
        {
            return new PartController(part, _rewardsAvailabilityChanged);
        }

        // PORTED_RVA: 0x4da9f7c
        private static ICollectionUnitModels<ITrophyRoadChapterPart> CollectParts(IEnumerable<ITrophyRoadChapter> chapters)
        {
            EventList<ITrophyRoadChapterPart> list = new EventList<ITrophyRoadChapterPart>();
            foreach (ITrophyRoadChapter chapter in chapters)
            {
                foreach (ITrophyRoadChapterPart part in chapter.Parts.Values)
                {
                    list.Add(part);
                }
            }

            return list;
        }
    }
}
