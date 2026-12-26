// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ChestViewStateContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ChestViewStateContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform ChestViewStateParentTransform;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot> ChestViewStateSlots = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.ChestViewStateSlot>();

        // PORTED_RVA: 0x4c22360
        public ChestViewStateContainer()
        {
        }
    }
}
