// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.LaboratoryStatsAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class LaboratoryStatsAnalyticsDescription
    {
        // PORTED_RVA: 0x5f505d8
        public string LocationId { get; }

        // PORTED_RVA: 0x5f505e0
        public string GlobalMapLocationId { get; }

        // PORTED_RVA: 0x5f505e8
        public string CountEnterLocationId { get; }

        // PORTED_RVA: 0x5f505f0
        public string CurrencyResourceId { get; }

        // PORTED_RVA: 0x5f505f8
        public HashSet<string> LocationLevels { get; }

        // PORTED_RVA: 0x5f50600
        public Dictionary<string, string> SectorEnterTriggers { get; }

        // PORTED_RVA: 0x5f50608
        public Dictionary<string, string> SectorCompleteTriggers { get; }

        // PORTED_RVA: 0x5f50610
        public HashSet<string> RoomTriggers { get; }

        // PORTED_RVA: 0x5f50618
        public HashSet<string> SectorIds { get; }

        // PORTED_RVA: 0x5f50620
        public LaboratoryStatsAnalyticsDescription(IDictionary<string, object> descrNode)
        {
            LocationId = descrNode.GetString("location_id", string.Empty);
            GlobalMapLocationId = descrNode.GetString("global_map_location_id", string.Empty);
            CountEnterLocationId = descrNode.GetString("count_enter_location_id", string.Empty);
            CurrencyResourceId = descrNode.GetString("currency_resource_id", string.Empty);
            LocationLevels = descrNode.GetHashSetString("location_levels");
            SectorEnterTriggers = descrNode.TryGetDictionary("sector_enter_triggers");
            SectorCompleteTriggers = descrNode.TryGetDictionary("sector_complete_triggers");
            RoomTriggers = descrNode.GetHashSetString("room_triggers");
            SectorIds = new HashSet<string>(SectorEnterTriggers.Values);
        }
    }
}
