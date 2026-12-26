// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FueledBuildingUiHudContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FueledBuildingUiHudContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _fuelDemandGo;

        // PORTED_RVA: 0x4c37a18
        public void SetHudObjectActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, isActive);
        }

        // PORTED_RVA: 0x4c37a38
        public void DisableFuelDemand()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_fuelDemandGo, false);
        }

        // PORTED_RVA: 0x4c37a48
        public void EnableFuelDemand()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_fuelDemandGo, true);
        }

        // PORTED_RVA: 0x4c37a58
        public FueledBuildingUiHudContainer()
        {
        }
    }
}
