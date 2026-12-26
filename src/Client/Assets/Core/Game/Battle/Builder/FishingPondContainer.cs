// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FishingPondContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FishingPondContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IFishingPlaceContainer
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform[] _places;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.SfxFishController _sfxFish;

        // PORTED_RVA: 0x4c36ce0
        public global::UnityEngine.Transform[] InsertPlaces
        {
            get => _places;
        }

        // PORTED_RVA: 0x4c36ce8
        public global::Assets.Core.Any.SfxFishController SfxFishController
        {
            get => _sfxFish;
        }

        // PORTED_RVA: 0x4c36cf0
        public void InitTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4c36cf4
        public void UpdateTrigger(bool state)
        {
        }

        // PORTED_RVA: 0x4c36cf8
        public FishingPondContainer()
        {
        }
    }
}
