// PORTED_CLASS: Assets.Core.Game.Battle.Builder.MultiCatHouseStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class MultiCatHouseStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateUnityEvent ViewState;
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.CatHouseTransformSet> CatSlots = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.CatHouseTransformSet>();
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform SpawnPoint;
        public global::UnityEngine.Transform ExitPoint;
        public float CatReleaseDistance = 3f;

        // PORTED_RVA: 0x4c3ace4
        public MultiCatHouseStructureContainer()
        {
        }
    }
}
