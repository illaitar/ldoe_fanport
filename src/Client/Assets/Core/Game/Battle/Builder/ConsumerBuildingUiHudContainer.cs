// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ConsumerBuildingUiHudContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ConsumerBuildingUiHudContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _electricityGo;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _waterSupplyGo;

        // PORTED_RVA: 0x4c264fc
        public void SetHudObjectActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, isActive);
        }

        // PORTED_RVA: 0x4c2651c
        public void DisableConsumerDemandHuds()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_electricityGo, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_waterSupplyGo, false);
        }

        // PORTED_RVA: 0x4c26548
        public void EnableElectricityDemand()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_electricityGo, true);
        }

        // PORTED_RVA: 0x4c26558
        public void EnableWaterDemand()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_waterSupplyGo, true);
        }

        // PORTED_RVA: 0x4c26568
        public ConsumerBuildingUiHudContainer()
        {
        }
    }
}
