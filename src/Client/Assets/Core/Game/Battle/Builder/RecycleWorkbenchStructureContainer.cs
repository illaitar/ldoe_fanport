// PORTED_CLASS: Assets.Core.Game.Battle.Builder.RecycleWorkbenchStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class RecycleWorkbenchStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform BoxSlot;
        public global::UnityEngine.Transform DragBoxUseTransform;
        public global::UnityEngine.Collider DragBoxUseCollider;

        // PORTED_RVA: 0x4c44404
        public RecycleWorkbenchStructureContainer()
        {
        }
    }
}
