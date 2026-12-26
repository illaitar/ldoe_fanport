// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.BunkerSceneCombinedRoof
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker
{
    [Serializable]
    public class BunkerSceneCombinedRoof
    {
        public GameObject CombinedObject;
        public List<int> CoordsKeys = new List<int>();

        // PORTED_RVA: 0x4b83c20
        public BunkerSceneCombinedRoof()
        {
        }
    }
}
