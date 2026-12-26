// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.OutOfPlayerVisionSpawnPosition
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
    public class OutOfPlayerVisionSpawnPosition : LocationSpawnPosition
    {
        private readonly float _radius;

        // PORTED_RVA: 0x5cda9b0
        public OutOfPlayerVisionSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _radius = descrNode.GetFloat("radius", 0f);
        }

        // PORTED_RVA: 0x5cdaa20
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
            Vector3 pos = new Vector3(xRange * rx + minX, 0f, zRange * rz + minZ);
            float dx = pos.x - playerPos.x;
            float dz = pos.z - playerPos.z;
            if (dx * dx + dz * dz < _radius * _radius)
            {
                Vector3 dir = new Vector3(xRange * 0.5f + minX - playerPos.x, 0f, zRange * 0.5f + minZ - playerPos.z);
                if (dir == Vector3.zero)
                {
                    dir = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.right;
                }
                pos = playerPos + dir.normalized * _radius;
            }
            return pos;
        }
    }
}
