// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDishMenuItemEntryContainer
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDishMenuItemEntryContainer : MonoBehaviour
    {
        [SerializeField]
        public Button _button;
        [SerializeField]
        private Image _itemImage;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private GameObject _lockedIcon;
        [SerializeField]
        private CookingDishMenuItemProgressBarContainer _progressBarContainer;

        // PORTED_RVA: 0x5100b0c
        public Button Button => _button;

        // PORTED_RVA: 0x5100b14
        public Image ItemImage => _itemImage;

        // PORTED_RVA: 0x5100b1c
        public CustomText Title => _title;

        // PORTED_RVA: 0x5100b24
        public GameObject LockedIcon => _lockedIcon;

        // PORTED_RVA: 0x5100b2c
        public CookingDishMenuItemProgressBarContainer ProgressBarContainer => _progressBarContainer;

        // PORTED_RVA: 0x5100474
        public void Setup(Sprite spriteItem, string titleText, bool isLockedIcon)
        {
            _itemImage.sprite = spriteItem;
            _itemImage.SetNativeSize();
            _title.text = titleText;
            _lockedIcon.SetSafeActive(isLockedIcon);
        }

        // PORTED_RVA: 0x5100b34
        public CookingDishMenuItemEntryContainer()
        {
        }
    }
}
