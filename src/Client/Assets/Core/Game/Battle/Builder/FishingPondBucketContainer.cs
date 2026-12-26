// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FishingPondBucketContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FishingPondBucketContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Builder.IHidableObjectContainer
    {
        public global::UnityEngine.Renderer BucketRenderer;

        // PORTED_RVA: 0x4c36ccc
        public void SetVisible(bool visible)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(RootGo, visible);
        }

        // PORTED_RVA: 0x4c36cd8
        public FishingPondBucketContainer()
        {
        }
    }
}
