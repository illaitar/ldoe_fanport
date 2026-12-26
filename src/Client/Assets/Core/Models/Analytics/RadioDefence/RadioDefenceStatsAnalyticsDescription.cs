// PORTED_CLASS: Assets.Core.Models.Analytics.RadioDefence.RadioDefenceStatsAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Analytics.RadioDefence
{
    public class RadioDefenceStatsAnalyticsDescription
    {
        // PORTED_RVA: 0x5f4db3c
        public string Category { get; }

        // PORTED_RVA: 0x5f4db44
        public string ProducerId { get; }

        // PORTED_RVA: 0x5f4db4c
        public string ActiveTrigger { get; }

        // PORTED_RVA: 0x5f4db54
        public string FailedTrigger { get; }

        // PORTED_RVA: 0x5f4db5c
        public string ProgressResourceId { get; }

        // PORTED_RVA: 0x5f4db64
        public string ElapsedResourceId { get; }

        // PORTED_RVA: 0x5f4db6c
        public List<string> BuffFlags { get; }

        // PORTED_RVA: 0x5f4db74
        public HashSet<string> EventStructureIds { get; }

        // PORTED_RVA: 0x5f4db7c
        public HashSet<string> EventStructureWeapons { get; }

        // PORTED_RVA: 0x5f4db84
        public HashSet<string> TurretWeapons { get; }

        // PORTED_RVA: 0x5f4db8c
        public RadioDefenceStatsAnalyticsDescription(IDictionary<string, object> descrNode)
        {
            Category = descrNode.GetString("category", string.Empty);
            ProducerId = descrNode.GetString("producer_id", string.Empty);
            ActiveTrigger = descrNode.GetString("active_trigger", string.Empty);
            FailedTrigger = descrNode.GetString("failed_trigger", string.Empty);
            ProgressResourceId = descrNode.GetString("progress_resource", string.Empty);
            ElapsedResourceId = descrNode.GetString("elapsed_resource", string.Empty);
            BuffFlags = descrNode.GetStringList("buff_flags") ?? new List<string>();
            EventStructureIds = descrNode.GetHashSetString("event_structure_ids") ?? new HashSet<string>();
            EventStructureWeapons = descrNode.GetHashSetString("event_structure_weapons") ?? new HashSet<string>();
            TurretWeapons = descrNode.GetHashSetString("turret_weapons") ?? new HashSet<string>();
        }
    }
}
