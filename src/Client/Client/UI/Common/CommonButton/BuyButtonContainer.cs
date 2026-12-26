using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.UI.Common.CommonButton
{
    public class BuyButtonContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x4a1d310
        // PORTED_RVA: 0x4a1d318
        [field: SerializeField]
        public CustomText PriceText { get; private set; }

        // PORTED_RVA: 0x4a1d320
        // PORTED_RVA: 0x4a1d328
        [field: SerializeField]
        public Image PriceIcon { get; private set; }

        // PORTED_RVA: 0x4a1d330
        // PORTED_RVA: 0x4a1d338
        [field: SerializeField]
        public Button BuyButton { get; private set; }

        // PORTED_RVA: 0x4a1d340
        public BuyButtonContainer()
        {
        }
    }
}
