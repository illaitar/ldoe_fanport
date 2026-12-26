// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BreakingWeaponStandController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BreakingWeaponStandController : global::Assets.Core.Game.Battle.Builder.BreakingFurnitureController
    {
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> UnbkrokenGameObjects = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

        // PORTED_RVA: 0x4bf142c
        protected override void UpdateStates(bool value)
        {
            base.UpdateStates(value);
            foreach (global::UnityEngine.GameObject gameObject in UnbkrokenGameObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, !value);
            }
        }

        // PORTED_RVA: 0x4bf1570
        public BreakingWeaponStandController()
        {
        }
    }
}
