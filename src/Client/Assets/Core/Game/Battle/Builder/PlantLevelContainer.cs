// PORTED_CLASS: Assets.Core.Game.Battle.Builder.PlantLevelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class PlantLevelContainer : global::UnityEngine.MonoBehaviour
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> MainRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> RemainRenderers = new global::System.Collections.Generic.List<global::UnityEngine.Renderer>();
        public global::UnityEngine.Rigidbody Rigidbody;
        public global::UnityEngine.Transform Transform;

        // PORTED_RVA: 0x4c3ffa8
        public PlantLevelContainer()
        {
        }
    }
}
