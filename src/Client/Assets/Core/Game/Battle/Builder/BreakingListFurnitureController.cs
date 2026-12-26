// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BreakingListFurnitureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BreakingListFurnitureController : global::Assets.Core.Game.Battle.Builder.BreakingFurnitureController
    {
        public global::System.Collections.Generic.List<global::UnityEngine.Renderer> BrokenRenderers;

        // PORTED_RVA: 0x4bf12dc
        protected override void UpdateStates(bool value)
        {
            base.UpdateStates(value);
            foreach (global::UnityEngine.Renderer renderer in BrokenRenderers)
            {
                renderer.enabled = value;
            }
        }

        // PORTED_RVA: 0x4bf1428
        public BreakingListFurnitureController()
        {
        }
    }
}
