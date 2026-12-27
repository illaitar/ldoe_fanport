// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Models.TrophyRoadSectionChains
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Models
{
    public sealed class TrophyRoadSectionChains
    {
        // PORTED_RVA: 0x4e0aca8
        public string Id { get; }

        // PORTED_RVA: 0x4e0acb0
        public string FallbackChainId { get; }

        // PORTED_RVA: 0x4e0acb8
        public IReadOnlyDictionary<string, IReadOnlyList<TrophyRoadChapterRef>> Chains { get; }

        // PORTED_RVA: 0x4e0acc0
        public TrophyRoadSectionChains(string id, string fallbackChainId, IReadOnlyDictionary<string, IReadOnlyList<TrophyRoadChapterRef>> chains)
        {
            Id = id;
            FallbackChainId = fallbackChainId;
            Chains = chains;
        }
    }
}
