// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.WaveSpawnEntry
using System;
using System.Collections.Generic;
using Extensions;
using LocalPackages.Producer.Common.Blackboard;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public class WaveSpawnEntry
    {
        // PORTED_RVA: 0x46238f8
        public string EntityId { get; }

        // PORTED_RVA: 0x4623900
        public int Count { get; }

        // PORTED_RVA: 0x4623908
        public SpawnType SpawnType { get; }

        // PORTED_RVA: 0x4623910
        public bool IsSpawnTypeValid { get; }

        // PORTED_RVA: 0x4623918
        public string SpawnLocationId { get; }

        // PORTED_RVA: 0x4623920
        public string SpawnZoneId { get; }

        // PORTED_RVA: 0x4623928
        public Vector3 SpawnPosition { get; }

        // PORTED_RVA: 0x4623934
        public float SpawnRadius { get; }

        // PORTED_RVA: 0x462393c
        public float SpawnBorder { get; }

        // PORTED_RVA: 0x4623944
        public string PoiId { get; }

        // PORTED_RVA: 0x462394c
        public string PointGroup { get; }

        // PORTED_RVA: 0x4623954
        public bool SnapToNavMesh { get; }

        // PORTED_RVA: 0x462395c
        public string Behaviour { get; }

        // PORTED_RVA: 0x4623964
        public string ProducerId { get; }

        // PORTED_RVA: 0x462396c
        public bool LinkProducerBlackboard { get; }

        // PORTED_RVA: 0x4623974
        public List<BlackboardInjectionEntry> BlackboardInjections { get; }

        // PORTED_RVA: 0x462397c
        public WaveSpawnEntry(IDictionary<string, object> data)
        {
            EntityId = data.GetString("entity_id", string.Empty);
            Count = data.GetInt("count", 1);
            string spawnTypeRaw = data.GetString("spawn_type", "zone");
            IsSpawnTypeValid = Enum.TryParse(spawnTypeRaw.Replace("_", string.Empty), true, out SpawnType parsedSpawnType);
            SpawnType = IsSpawnTypeValid ? parsedSpawnType : SpawnType.Zone;
            SpawnLocationId = data.GetString("spawn_location_id", string.Empty);
            SpawnZoneId = data.GetString("spawn_zone_id", string.Empty);
            SpawnPosition = ReadSpawnPosition(data);
            SpawnRadius = data.GetFloat("spawn_radius", 5f);
            SpawnBorder = data.GetFloat("spawn_border", 2f);
            PoiId = data.GetString("poi_id", string.Empty);
            PointGroup = data.GetString("point_group", string.Empty);
            SnapToNavMesh = data.GetBool("snap_to_navmesh", false);
            Behaviour = data.GetString("behaviour", string.Empty);
            ProducerId = data.GetString("producer_id", string.Empty);
            LinkProducerBlackboard = data.GetBool("link_producer_blackboard", false);
            BlackboardInjections = new List<BlackboardInjectionEntry>();

            foreach (object item in data.GetObjectList("blackboard"))
            {
                if (item is IDictionary<string, object> dict)
                {
                    BlackboardInjections.Add(new BlackboardInjectionEntry(dict));
                }
            }
        }

        // PORTED_RVA: 0x46240d8
        private static Vector3 ReadSpawnPosition(IDictionary<string, object> data)
        {
            if (!data.TryGetValue("spawn_position", out object raw))
            {
                return Vector3.zero;
            }

            if (raw is Vector3 vec)
            {
                return vec;
            }

            return data.GetVector3("spawn_position");
        }
    }
}
