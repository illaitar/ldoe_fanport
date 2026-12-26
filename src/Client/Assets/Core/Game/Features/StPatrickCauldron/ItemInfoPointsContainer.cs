// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.ItemInfoPointsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class ItemInfoPointsContainer : MonoBehaviour
    {
        public Image Icon;
        public CustomText Title;
        public ButtonControl Button;
        [Space]
        public GameObject SimplePointsGo;
        public CustomText SimplePoints;
        [Space]
        public GameObject GoldPointsGo;
        public CustomText GoldPoints;
        public GameObject SilverPointsGo;
        public CustomText SilverPoints;
        public GameObject BronzePointsGo;
        public CustomText BronzePoints;

        // PORTED_RVA: 0x4860770
        public ItemInfoPointsContainer()
        {
        }
    }
}
