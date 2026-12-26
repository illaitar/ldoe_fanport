// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.PointOfInterestPointSpawnPosition
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class PointOfInterestPointSpawnPosition : LocationSpawnPosition
    {
        private readonly string _spawnPointId;
        private ShuffledBag<Vector3> _bag;

        // PORTED_RVA: 0x5cdb710
        public PointOfInterestPointSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _spawnPointId = descrNode.GetString("spawn_point_id", "");
        }

        // PORTED_RVA: 0x5cdb79c
        public void PreparePositions(LocationModel location, string pointOfInterestId)
        {
            if (location.ActiveMajorMinorPointsOfInterests.TryGetValue(pointOfInterestId, out MajorMinorPointOfInterestModel poi)
                && poi.Description.SpawnPoints.TryGetValue(_spawnPointId, out List<Vector3> points))
            {
                _bag = new ShuffledBag<Vector3>(points);
            }
        }

        // PORTED_RVA: 0x5cdb8b8
        public Vector3 GenerateFromSpawnPoints()
        {
            return _bag != null ? _bag.Next() : Vector3.zero;
        }

        // PORTED_RVA: 0x5cdb948
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            return Vector3.zero;
        }
    }
}
