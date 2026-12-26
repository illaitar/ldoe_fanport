// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterPoolItemIdsOverrideDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterPoolItemIdsOverrideDescription : Description.Description
    {
        // PORTED_RVA: 0x5e02e4c
        public string GlobalMapPointPoolItemId { get; }

        // PORTED_RVA: 0x5e02e54
        public string GlobalEventPointerPoolItemId { get; }

        // PORTED_RVA: 0x5e01f54
        public RegionalEncounterPoolItemIdsOverrideDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GlobalMapPointPoolItemId = descrNode.GetString("global_map_point_pool_item_id", string.Empty);
            GlobalEventPointerPoolItemId = descrNode.GetString("global_event_pointer_pool_item_id", string.Empty);
        }
    }
}
