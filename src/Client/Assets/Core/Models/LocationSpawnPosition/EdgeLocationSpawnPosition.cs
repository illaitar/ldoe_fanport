// PORTED_CLASS: Assets.Core.Models.LocationSpawnPosition.EdgeLocationSpawnPosition
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.Location;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.LocationSpawnPosition
{
    public class EdgeLocationSpawnPosition : LocationSpawnPosition
    {
        protected readonly float _border;

        // PORTED_RVA: 0x5cd9ea4
        public EdgeLocationSpawnPosition(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _border = descrNode.GetFloat("border", 0f);
        }

        // PORTED_RVA: 0x5cd9fa0
        public override Vector3 Generate(IEntity player, IEntity location)
        {
            ILocationBorders borders = location is LocationModel locationModel
                ? (ILocationBorders)locationModel.Description
                : References.Instance.LocationLites[location.Id];
            int side = Random.Range(0, 2);
            int axis = Random.Range(0, 2);
            return GetEdgePosition(side, axis, borders);
        }

        // PORTED_RVA: 0x5cda160
        private Vector3 GetEdgePosition(int side, int axis, ILocationBorders locationDescription)
        {
            float xRange = locationDescription.XRange;
            float zRange = locationDescription.ZRange;
            float t = Random.Range(0f, 1f);
            float x;
            float z;
            if (side == 0)
            {
                if (axis == 0)
                {
                    x = xRange * t + locationDescription.MinBorderX;
                    z = locationDescription.MinBorderZ + _border;
                }
                else
                {
                    x = locationDescription.MinBorderX + _border;
                    z = zRange * t + locationDescription.MinBorderZ;
                }
            }
            else if (axis == 0)
            {
                x = xRange * t + locationDescription.MinBorderX;
                z = locationDescription.MaxBorderZ - _border;
            }
            else
            {
                x = locationDescription.MaxBorderX - _border;
                z = zRange * t + locationDescription.MinBorderZ;
            }
            return new Vector3(x, 0f, z);
        }
    }
}
