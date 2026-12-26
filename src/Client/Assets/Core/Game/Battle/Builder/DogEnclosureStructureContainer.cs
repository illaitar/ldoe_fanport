// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DogEnclosureStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DogEnclosureStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        public global::Assets.Core.Game.Battle.Builder.DogEnclosureFeedStructureController FeedUseController;
        public global::Assets.Core.Game.Battle.Builder.DogEnclosureBreedingStructureController BreedingController;
        public global::Assets.Core.Game.Battle.Location.DogEnclosure.DogsEnclosureViewContainer DogEnclosureViewContainer;
        public global::UnityEngine.Transform LookAtTransform;
        public global::Assets.Core.Game.Battle.Builder.BuilderHatchController BuilderHatchController;

        // PORTED_RVA: 0x4c2a9a0
        public DogEnclosureStructureContainer()
        {
        }
    }
}
