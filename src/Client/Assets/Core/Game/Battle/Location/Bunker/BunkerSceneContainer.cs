// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.BunkerSceneContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker
{
    public class BunkerSceneContainer : MonoBehaviour
    {
        public List<BunkerSceneObjectController> Characters = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Containers = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Doors = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Roof = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Spawns = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Traps = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Triggers = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Collections = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Elevators = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> PointsOfInterest = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Lights = new List<BunkerSceneObjectController>();
        public List<BunkerSceneObjectController> Researches = new List<BunkerSceneObjectController>();
        [Space]
        public List<BunkerSceneCombinedRoof> CombinedRoof = new List<BunkerSceneCombinedRoof>();
        [Space]
        public List<int> WallsGrid = new List<int>();
        public int WallsGridSizeX;
        public int WallsGridSizeZ;
        public BakeVertexLight BakeVertexLight;

        // PORTED_RVA: 0x4b83ca8
        public BunkerSceneContainer()
        {
        }
    }
}
