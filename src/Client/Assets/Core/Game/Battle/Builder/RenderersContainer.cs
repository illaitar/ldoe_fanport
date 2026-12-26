// PORTED_CLASS: Assets.Core.Game.Battle.Builder.RenderersContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class RenderersContainer : global::Assets.Core.GameCache.SinglePoolItemController
    {
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::UnityEngine.Renderer> _renderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Material DefaultMaterial;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Material DisabledMaterial;

        // PORTED_RVA: 0x4c45ab4
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> Renderers => _renderers;

        // PORTED_RVA: 0x4c45abc
        public void SetTransparentMaterial(bool isTransparent)
        {
            global::UnityEngine.Material material = isTransparent ? DisabledMaterial : DefaultMaterial;
            foreach (global::UnityEngine.Renderer renderer in _renderers)
            {
                renderer.sharedMaterial = material;
            }
        }

        // PORTED_RVA: 0x4c45c0c
        public RenderersContainer()
        {
        }
    }
}
