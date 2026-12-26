// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ProducerBuildingUiHudContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ProducerBuildingUiHudContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _electricityGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _electricityAmountLabel;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _waterSupplyGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _waterSypplyAmountLabel;

        // PORTED_RVA: 0x4c42038
        public void SetHudObjectActive(bool isActive)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(gameObject, isActive);
        }

        // PORTED_RVA: 0x4c42058
        public void DisableProducerResourceHuds()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_electricityGo, false);
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_waterSupplyGo, false);
        }

        // PORTED_RVA: 0x4c42084
        public void EnableElectricityProductionHud(double electricityValue)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_electricityGo, true);
            _electricityAmountLabel.text = electricityValue.ToString("0");
        }

        // PORTED_RVA: 0x4c4210c
        public void EnableWaterProductionHud(double waterValue)
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_waterSupplyGo, true);
            _waterSypplyAmountLabel.text = waterValue.ToString("0");
        }

        // PORTED_RVA: 0x4c42194
        public ProducerBuildingUiHudContainer()
        {
        }
    }
}
