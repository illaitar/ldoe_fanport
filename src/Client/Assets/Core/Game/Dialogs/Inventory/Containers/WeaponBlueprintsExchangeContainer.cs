// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.WeaponBlueprintsExchangeContainer
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class WeaponBlueprintsExchangeContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Image TitleIcon;
        public CustomText TitleLabel;
        [SpaceAttribute]
        public Image AvatarIcon;
        public CustomText MessageLabel;
        [SpaceAttribute]
        public List<Image> PriceIcons;
        public List<Image> PriceArrows;
        [SpaceAttribute]
        public Image PriceIcon;
        public CustomText PriceLabel;
        public GameObject PriceNotifyLabelGo;
        [SpaceAttribute]
        public StackDropController StackDropController;
        [SpaceAttribute]
        public ScaleAnimation ScaleAnimation;
        public CounterAnimation CounterAnimation;
        public SpriteFeelAnimation SpriteFeelAnimation;
        [SpaceAttribute]
        public Image RewardIcon;
        public Animation RewardCellAnimation;
        public CustomText RewardAmountLabel;
        [SpaceAttribute]
        public Button TakeButton;
        public CustomText TakeButtonLabel;

        // PORTED_RVA: 0x5145378
        public void SetIcons(GameManager manager, List<string> icons)
        {
            int index = 0;
            if (icons.Count == 2)
            {
                PriceStackVisible(0, false);
                index = 1;
            }
            foreach (string icon in icons)
            {
                PriceStackVisible(index, true);
                PriceIcons[index].sprite = manager.LoadManager.GetSprite(icon);
                PriceIcons[index].SetNativeSize();
                index++;
            }
            while (index < PriceIcons.Count)
            {
                PriceStackVisible(index, false);
                index++;
            }
        }

        // PORTED_RVA: 0x51455e4
        private void PriceStackVisible(int index, bool state)
        {
            PriceIcons[index].enabled = state;
            PriceArrows[index].gameObject.SetActive(state);
        }

        // PORTED_RVA: 0x514567c
        public WeaponBlueprintsExchangeContainer()
        {
        }
    }
}
