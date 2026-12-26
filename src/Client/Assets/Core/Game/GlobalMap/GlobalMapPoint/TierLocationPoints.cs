// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.TierLocationPoints
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using UnityEngine;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class TierLocationPoints : MonoBehaviour
    {
        public string TierId;

        public GameObject Root;

        public ScaleAnimation Animation;

        public List<MapLocation> LocationPoints;

        // PORTED_RVA: 0x4859010
        public TierLocationPoints()
        {
        }
    }
}
