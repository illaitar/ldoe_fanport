// PORTED_CLASS: Assets.Core.Game.Battle.Location.DogEnclosure.DogsEnclosureViewContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.DogEnclosure
{
    public class DogsEnclosureViewContainer : MonoBehaviour
    {
        public List<CategorizedPetPrefab> DogPrefabs;
        public List<CategorizedPetPrefab> PuppyPrefabs;
        public Transform InstancesContainer;
        [Space]
        public Transform DogsSpawnPointDefault;
        public Transform[] DogsSpawnPoints;
        [Space]
        public Transform PuppiesSpawnPointDefault;
        public Transform[] PuppiesSpawnPoints;
        [Space]
        public List<Transform> PuppiesPlayPoints = new List<Transform>();
        public List<Transform> PuppiesFoodPoints = new List<Transform>();

        // PORTED_RVA: 0x4b735b4
        public DogsEnclosureViewContainer()
        {
        }
    }
}
