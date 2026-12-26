// PORTED_CLASS: Assets.Core.Models.Location.PlacementZoneDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class PlacementZoneDescription : ZoneDescription
    {
        // PORTED_RVA: 0x5d0c308
        // PORTED_RVA: 0x5d0c310
        public int SubSeed { get; set; }
        // PORTED_RVA: 0x5d0c318
        // PORTED_RVA: 0x5d0c320
        public float Density { get; set; } = 0.125f;
        // PORTED_RVA: 0x5d0c328
        // PORTED_RVA: 0x5d0c330
        public byte Order { get; set; }
        // PORTED_RVA: 0x5d0c338
        // PORTED_RVA: 0x5d0c340
        public float DestroyFactor { get; set; } = 0.5f;
        // PORTED_RVA: 0x5d0c348
        // PORTED_RVA: 0x5d0c350
        public float ShiftTolerance { get; set; } = 0.5f;
        // PORTED_RVA: 0x5d0c358
        // PORTED_RVA: 0x5d0c360
        public float BorderFillingInset { get; set; } = 9999f;
        // PORTED_RVA: 0x5d0c368
        // PORTED_RVA: 0x5d0c370
        public float BorderFillingOffset { get; set; }
        // PORTED_RVA: 0x5d0c378
        // PORTED_RVA: 0x5d0c380
        public IList<ZoneSpawnDescription> ZoneSpawns { get; set; }

        // PORTED_RVA: 0x5d0c388
        public PlacementZoneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SubSeed = descrNode.GetInt("sub_seed", 0);
            Order = (byte)descrNode.GetInt("order", 0);
            Density = descrNode.GetFloat("density", 0.125f);
            DestroyFactor = descrNode.GetFloat("destroy_factor", 0.5f);
            ShiftTolerance = descrNode.GetFloat("shift_tolerance", 0.5f);
            BorderFillingInset = descrNode.GetFloat("border_filling_inset", 9999f);
            BorderFillingOffset = descrNode.GetFloat("border_filling_offset", 0f);
            ZoneSpawns = new List<ZoneSpawnDescription>();
            foreach (IDictionary<string, object> zoneSpawnNode in descrNode.GetNodeList("zone_spawns"))
            {
                ZoneSpawns.Add(new ZoneSpawnDescription(string.Empty, zoneSpawnNode));
            }
        }

        // PORTED_RVA: 0x5d0c9e8
        public PlacementZoneDescription(string id)
            : base(id)
        {
            ZoneSpawns = new List<ZoneSpawnDescription>();
        }
    }
}
