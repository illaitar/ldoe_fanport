// PORTED_CLASS: Assets.Core.Game.Battle.Builder.PlantStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class PlantStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.RawMaterialPrefab> RawMaterialPrefabs = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Builder.RawMaterialPrefab>();
        public string DefaultRawMaterialId = "0";
        public global::UnityEngine.GameObject Parent;
        public global::UnityEngine.MeshRenderer CombineRenderer;
        public global::UnityEngine.Vector2 FallDirection;
        public float DissolveSpeed = 1f;

        // PORTED_RVA: 0x4c40054
        public PlantStructureContainer()
        {
        }
    }
}
