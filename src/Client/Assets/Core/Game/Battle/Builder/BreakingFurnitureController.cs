// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BreakingFurnitureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BreakingFurnitureController : global::UnityEngine.MonoBehaviour
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> UnbrokenRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        public global::UnityEngine.Renderer BrokenRenderer;
        public global::System.Collections.Generic.List<global::UnityEngine.Collider> Colliders = new global::System.Collections.Generic.List<global::UnityEngine.Collider>();
        public global::System.Collections.Generic.List<global::UnityEngine.Behaviour> Components = new global::System.Collections.Generic.List<global::UnityEngine.Behaviour>();
        public global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshObstacle> Obstacles = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshObstacle>();
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> GameObjects = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        public global::Assets.Core.Any.SfxInstanceController DestructionSfx;
        public global::Assets.Core.Game.Battle.Location.MiniMap.MinimapIconController MinimapIcon;
        public global::UnityEngine.Mesh MinimapIconMesh;
        public global::UnityEngine.Mesh BrokenMinimapIconMesh;

        // PORTED_RVA: 0x4bf0a74
        public void SetBroken(bool value, bool immediate = false)
        {
            if (value && !immediate && DestructionSfx != null)
            {
                DestructionSfx.Play();
            }

            UpdateStates(value);
        }

        // PORTED_RVA: 0x4bf0b20
        protected virtual void UpdateStates(bool value)
        {
            BrokenRenderer.enabled = value;
            foreach (global::UnityEngine.Renderer renderer in UnbrokenRenderers)
            {
                renderer.enabled = !value;
            }

            foreach (global::UnityEngine.AI.NavMeshObstacle obstacle in Obstacles)
            {
                obstacle.enabled = !value;
            }

            foreach (global::UnityEngine.Collider collider in Colliders)
            {
                collider.enabled = !value;
            }

            foreach (global::UnityEngine.Behaviour component in Components)
            {
                component.enabled = !value;
            }

            foreach (global::UnityEngine.GameObject gameObject in GameObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, !value);
            }

            if (BrokenMinimapIconMesh != MinimapIconMesh)
            {
                MinimapIcon.MeshFilter.mesh = value ? BrokenMinimapIconMesh : MinimapIconMesh;
            }
        }

        // PORTED_RVA: 0x4bf110c
        public BreakingFurnitureController()
        {
        }
    }
}
