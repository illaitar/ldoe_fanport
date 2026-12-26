// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadChapterRequest
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadChapterRequest
    {
        private readonly Trigger _requested;

        // PORTED_RVA: 0x4da08c4
        public ITrigger Requested => _requested;

        // PORTED_RVA: 0x4da08cc
        // PORTED_RVA: 0x4da08d4
        public TrophyRoadChapterModel Chapter { get; private set; }

        // PORTED_RVA: 0x4da08dc
        // PORTED_RVA: 0x4da08e4
        public bool IsAnimated { get; private set; }

        // PORTED_RVA: 0x4da094c
        public TrophyRoadChapterRequest()
        {
            _requested = new Trigger();
        }

        // PORTED_RVA: 0x4da08ec
        public void Call(TrophyRoadChapterModel chapter, bool isAnimated)
        {
            Chapter = chapter;
            IsAnimated = isAnimated;
            _requested.Call();
        }

        // PORTED_RVA: 0x4da0928
        public void Clear()
        {
            Chapter = null;
            IsAnimated = false;
        }
    }
}
