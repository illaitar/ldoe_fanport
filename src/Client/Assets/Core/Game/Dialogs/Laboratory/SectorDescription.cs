// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.SectorDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class SectorDescription
    {
        // PORTED_RVA: 0x4fcedd4
        public int SectorIndex { get; }

        // PORTED_RVA: 0x4fceddc
        public string AvailabilityRequirementId { get; }

        // PORTED_RVA: 0x4fcede4
        public string SectorName { get; }

        // PORTED_RVA: 0x4fcedec
        public string SectorNameShort { get; }

        // PORTED_RVA: 0x4fcedf4
        public List<GroupDescription> PerksGroups { get; }

        // PORTED_RVA: 0x4fcedfc
        public List<GroupDescription> ThreatsGroups { get; }

        // PORTED_RVA: 0x4fce164
        public SectorDescription(IDictionary<string, object> sectorData)
        {
            PerksGroups = new List<GroupDescription>();
            ThreatsGroups = new List<GroupDescription>();
            SectorIndex = sectorData.GetInt("index", 0);
            AvailabilityRequirementId = sectorData.GetString("availability_requirement_id", string.Empty);
            SectorName = sectorData.GetString("sector_name", string.Empty);
            SectorNameShort = sectorData.GetString("sector_name_short", string.Empty);
            foreach (IDictionary<string, object> node in sectorData.GetNodeList("perks_groups"))
            {
                PerksGroups.Add(new GroupDescription(node));
            }
            foreach (IDictionary<string, object> node in sectorData.GetNodeList("threats_groups"))
            {
                ThreatsGroups.Add(new GroupDescription(node));
            }
        }
    }
}
