// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StacksToResource.StacksConversionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.StacksToResource
{
    public class StacksConversionContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject BarFeelGo;
        [Space]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [Space]
        public Image HeaderImage;
        public CustomText HeaderCaption;
        [Space]
        public CounterAnimation PointsCounter;
        public SpriteFeelAnimation BarFeelAnimation;
        [Space]
        public AnimatedStackDropController AnimatedStackDrop;
        [Space]
        public StacksConversionItemController[] Items;

        // PORTED_RVA: 0x509795c
        public StacksConversionContainer()
        {
        }
    }
}
