// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.FeedContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class FeedContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public List<Image> PriceIcons;
        [SpaceAttribute]
        public Image PriceIcon;
        public CustomText PriceLabel;
        [SpaceAttribute]
        public StackDropController StackDropController;
        [SpaceAttribute]
        public ScaleAnimation ScaleAnimation;
        [SpaceAttribute]
        public GameObject TimerPanelGo;
        public Color OutOfFoodFontColor;
        public CustomText LastFoodTimerTitleLabel;
        public CustomText LastFoodTimerLabel;
        [SpaceAttribute]
        public GameObject SpecialFoodPanelGo;
        [SpaceAttribute]
        public CustomText SpecialFoodTimerLabel;
        public Image SpecialFoodIcon;

        // PORTED_RVA: 0x5144284
        public FeedContainer()
        {
        }
    }
}
