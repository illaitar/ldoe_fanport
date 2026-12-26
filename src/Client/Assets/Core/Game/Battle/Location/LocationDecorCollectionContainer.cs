// PORTED_CLASS: Assets.Core.Game.Battle.Location.LocationDecorCollectionContainer
using Assets.Core.Game.Battle.Location.Generation;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class LocationDecorCollectionContainer : LocationDecorContainer
    {
        [Space]
        public float UseCircleRadius = 0.7f;
        [Space]
        public Transform UseTransform;
        [Space]
        public GameObject CollectionInconpleteGo;
        public GameObject CollectionConpleteGo;

        // PORTED_RVA: 0x4abc30c
        public LocationDecorCollectionContainer()
        {
        }
    }
}
