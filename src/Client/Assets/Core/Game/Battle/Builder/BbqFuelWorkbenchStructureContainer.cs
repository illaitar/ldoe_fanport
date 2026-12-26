// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BbqFuelWorkbenchStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BbqFuelWorkbenchStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> AdditionalObjects = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        [global::UnityEngine.SpaceAttribute]
        public string Sound;

        // PORTED_RVA: 0x4befa94
        public BbqFuelWorkbenchStructureContainer()
        {
        }
    }
}
