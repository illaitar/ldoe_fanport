// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.PlayerVisionSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.Location;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class PlayerVisionSpawnPosition : LocationSpawnPosition
    {
        private readonly float _radius;

        // PORTED_RVA: 0x5cdb18c
        public PlayerVisionSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x5cdb1fc
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            ILocationBorders borders = location is LocationModel locationModel
                ? (ILocationBorders)locationModel.Description
                : References.Instance.LocationLites[location.Id];
            float xRange = borders.XRange;
            float zRange = borders.ZRange;
            float rx = Random.Range(0f, 1f);
            float rz = Random.Range(0f, 1f);
            float minX = borders.MinBorderX;
            float minZ = borders.MinBorderZ;
            Vector3 playerPos = player.Get<CharacterModel>("character").Position;
            Vector3 dir = new Vector3(xRange * rx + minX - playerPos.x, 0f, zRange * rz + minZ - playerPos.z);
            return playerPos + dir.normalized * _radius;
        }
    }
}
