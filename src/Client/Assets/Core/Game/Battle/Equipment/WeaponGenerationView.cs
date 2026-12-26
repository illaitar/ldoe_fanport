// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class WeaponGenerationView : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Battle.Equipment.WeaponContainer WeaponContainer;
        public global::Assets.Core.Game.Battle.Equipment.ToolContainer ToolContainer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.SkinnedMeshRenderer SkinnedMeshRenderer;
        public global::UnityEngine.MeshFilter MeshFilter;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshFilter SecondWeaponMeshFilter;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform SfxContainer;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> SfxInstances = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> MeshRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        public global::System.Nullable<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData> CachedWeaponGenerationKey;
        public global::UnityEngine.Mesh RuntimeGeneratedMainMesh;

        // PORTED_RVA: 0x4ab69cc
        private void OnDestroy()
        {
            global::Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility.ReleaseView(this);
        }

        // PORTED_RVA: 0x4ab6a20
        public WeaponGenerationView()
        {
        }
    }
}
