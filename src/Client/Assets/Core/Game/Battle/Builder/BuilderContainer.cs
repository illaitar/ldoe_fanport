// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BuilderContainer : global::UnityEngine.MonoBehaviour
    {
        public global::UnityEngine.Transform DraftsTransform;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform FoundationsTransform;
        public global::UnityEngine.Material FoundationsDefaultMaterial;
        public global::UnityEngine.Material FoundationsDisabledMaterial;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform WallsTransform;
        public global::UnityEngine.Material WallsDefaultMaterial;
        public global::UnityEngine.Material WallsDisabledMaterial;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform WallDecorTransform;
        public global::UnityEngine.Material WallDecorDefaultMaterial;
        public global::UnityEngine.Material WallDecorDisabledMaterial;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform FurnitureTransform;
        public global::UnityEngine.Material FurnitureDefaultMaterial;
        public global::UnityEngine.Material FurnitureDisabledMaterial;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Material RoofDefaultMaterial;
        public global::UnityEngine.GameObject RoofPrefab;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Builder.BuilderSelectorController Selector;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateMaterialVariant GridMaterialSate;

        // PORTED_RVA: 0x4bf3bf8
        public BuilderContainer()
        {
        }
    }
}
