// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FishingPointContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FishingPointContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform[] _places;

        // PORTED_RVA: 0x4c36cbc
        public global::UnityEngine.Transform[] InsertPlaces => _places;

        // PORTED_RVA: 0x4c36cc4
        public FishingPointContainer()
        {
        }
    }
}
