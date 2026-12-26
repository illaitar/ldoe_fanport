// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCampSpot
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users;
using LocalPackages.Producer.Tasks;
using UnityEngine;

namespace Assets.Core.Models.Companions
{
    internal sealed class CompanionCampSpot
    {
        private Vector2Int _cell;
        private int _x;
        private int _y;
        private int _rotation;

        // PORTED_RVA: 0x44fc110
        // PORTED_RVA: 0x44fc118
        public IFurnitureBuilding Target { get; private set; }

        // PORTED_RVA: 0x44fc120
        public List<(Vector3, Vector3)> Points { get; } = new List<(Vector3, Vector3)>();

        // PORTED_RVA: 0x44fc594
        public CompanionCampSpot()
        {
        }

        // PORTED_RVA: 0x44fc128
        public void Set(IFurnitureBuilding target, Vector2Int cell)
        {
            Target = target;
            _cell = cell;
            _x = target.X;
            _y = target.Y;
            _rotation = target.RotationIndex;
        }

        // PORTED_RVA: 0x44fc2b8
        public void CopyFrom(CompanionCampSpot other)
        {
            Target = other.Target;
            _cell = other._cell;
            _x = other._x;
            _y = other._y;
            _rotation = other._rotation;
            Points.Clear();
            Points.AddRange(other.Points);
        }

        // PORTED_RVA: 0x44fc354
        public void Clear()
        {
            Target = null;
            Points.Clear();
        }

        // PORTED_RVA: 0x44fc3b4
        public bool IsUnchanged(LocationModel location, CompanionCampActivityDescription activity)
        {
            if (Target == null)
            {
                return false;
            }
            if (!activity.Accepts(Target))
            {
                return false;
            }
            if (Target.X != _x || Target.Y != _y || Target.RotationIndex != _rotation)
            {
                return false;
            }
            return ProducerFurnitureSpots.IsPlaced(location, Target, _cell);
        }
    }
}
