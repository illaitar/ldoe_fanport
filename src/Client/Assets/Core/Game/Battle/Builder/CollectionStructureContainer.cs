// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CollectionStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class CollectionStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> CollectionObjects = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

        // PORTED_RVA: 0x4c24b0c
        public CollectionStructureContainer()
        {
        }
    }
}
