// PORTED_CLASS: LocalPackages.Producer.Common.TaskDescriptions.DecorObjectSpawnEntryData
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace LocalPackages.Producer.Common.TaskDescriptions
{
    public class DecorObjectSpawnEntryData
    {
        // PORTED_RVA: 0x46205e0
        public string DecorObjectId { get; }

        // PORTED_RVA: 0x46205e8
        public Vector3 Position { get; }

        // PORTED_RVA: 0x46205f4
        public float Rotation { get; }

        // PORTED_RVA: 0x46205fc
        public string PoiId { get; }

        // PORTED_RVA: 0x4620604
        public DecorObjectSpawnEntryData(IDictionary<string, object> data)
        {
            DecorObjectId = data.GetString("decor_object_id", string.Empty);
            Position = data.GetVector3("position", default);
            Rotation = data.GetFloat("rotation", 0f);
            PoiId = data.GetString("poi_id", string.Empty);
        }
    }
}
