// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapPoint
using Assets.Core.Game.GlobalMap.Models;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap
{
    public sealed class MapPoint
    {
        // PORTED_RVA: 0x483d568
        public GlobalMapLocationDescription Description { get; }

        // PORTED_RVA: 0x483d570
        public Vector3 Position { get; }

        // PORTED_RVA: 0x483b058
        public MapPoint(GlobalMapLocationDescription description, Vector3 position)
        {
            Description = description;
            Position = position;
        }

        // PORTED_RVA: 0x483d57c
        public bool IsSame(MapPoint mapPoint)
        {
            return Description == mapPoint?.Description;
        }
    }
}
