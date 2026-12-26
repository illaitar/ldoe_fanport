// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.LocationObjectSpawnEntryData
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public class LocationObjectSpawnEntryData
    {
        // PORTED_RVA: 0x46211a0
        public string LocationObjectId { get; }

        // PORTED_RVA: 0x46211a8
        public Vector3 Position { get; }

        // PORTED_RVA: 0x46211b4
        public float Rotation { get; }

        // PORTED_RVA: 0x46211bc
        public string PoiId { get; }

        // PORTED_RVA: 0x46211c4
        public string ProducerId { get; }

        // PORTED_RVA: 0x46211cc
        public LocationObjectSpawnEntryData(IDictionary<string, object> data)
        {
            LocationObjectId = data.GetString("location_object_id", string.Empty);
            Position = data.GetVector3("position", default);
            Rotation = data.GetFloat("rotation", 0f);
            ProducerId = data.GetString("producer_id", string.Empty);
            PoiId = data.GetString("poi_id", string.Empty);
        }
    }
}
